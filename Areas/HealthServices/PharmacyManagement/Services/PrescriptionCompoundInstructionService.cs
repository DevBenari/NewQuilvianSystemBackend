using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Services
{
    /// <summary>
    /// Instruksi peracikan terstruktur pada racikan resep dan template — keputusan pemilik 06 (2026-12-01),
    /// FIN-13/14/21/22/24.
    ///
    /// Service ini hanya MENYIAPKAN perubahan pada DbContext; pemanggil menyimpannya dalam SaveChanges dan
    /// transaksi yang sama dengan racikan. Pemanggil resep wajib sudah lolos
    /// <c>PrescriptionAggregateService.EnsureEditableAsync</c> sebelum memanggil <see cref="ApplyAsync"/>.
    ///
    /// Aturan:
    /// <list type="bullet">
    /// <item><c>null</c> = tidak diubah (klien lama aman); <c>[]</c> = lepaskan semua; berisi = susunan lengkap.</item>
    /// <item>Id master wajib ada dan belum dihapus. Master NONAKTIF ditolak untuk pemasangan baru; instruksi
    /// yang sudah terpasang pada racikan ini boleh dipertahankan.</item>
    /// <item>Instruksi kembar dan Sequence kembar ditolak (FIN-21); Sequence disimpan 1..n.</item>
    /// <item>Snapshot LatinCode/nama/deskripsi dibuat sekali saat pemasangan dan tidak pernah diperbarui.</item>
    /// <item>Instruksi yang dilepas di-soft-delete. Pengiriman ulang susunan sama tidak membuat baris baru.</item>
    /// </list>
    ///
    /// Kompatibilitas aplikasi lama (FIN-24): aplikasi lama hanya membaca kolom teks
    /// <c>CompoundingInstruction</c>. Karena itu kolom itu menyimpan TEKS GABUNGAN: instruksi terstruktur
    /// ("LatinCode — Nama", urut Sequence, dipisah "; ") lalu catatan manual. Aplikasi baru mengembalikan
    /// catatan manual dengan <see cref="ExtractManualNote"/>; bila awalan tidak cocok (mis. teks diubah aplikasi
    /// lama), seluruh teks diperlakukan sebagai catatan sehingga tidak ada informasi yang hilang.
    /// </summary>
    public class PrescriptionCompoundInstructionService
    {
        public const int MaxInstructionsPerCompound = 20;
        public const int MaxLegacyTextLength = 1000;
        private const string Separator = "; ";

        private readonly ApplicationDbContext _dbContext;

        public PrescriptionCompoundInstructionService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>Mengembalikan pesan galat, atau null bila susunan sah (atau tidak dikirim).</summary>
        public async Task<string?> ValidateAsync(
            Guid? compoundId,
            List<PrescriptionCompoundInstructionRequest>? requests,
            CancellationToken cancellationToken = default)
        {
            if (requests == null || requests.Count == 0) return null;

            if (requests.Count > MaxInstructionsPerCompound)
                return $"Instruksi peracikan paling banyak {MaxInstructionsPerCompound} per racikan.";
            if (requests.Any(x => x.CompoundingInstructionId == Guid.Empty))
                return "Instruksi peracikan wajib dipilih dari master.";
            if (requests.Any(x => x.Sequence < 1))
                return "Urutan instruksi peracikan harus dimulai dari 1.";
            if (requests.Select(x => x.Sequence).Distinct().Count() != requests.Count)
                return "Urutan instruksi peracikan tidak boleh kembar.";
            if (requests.Select(x => x.CompoundingInstructionId).Distinct().Count() != requests.Count)
                return "Instruksi peracikan yang sama dipilih lebih dari sekali.";

            var ids = requests.Select(x => x.CompoundingInstructionId).ToList();
            var masters = await _dbContext.MstCompoundingInstructions.AsNoTracking()
                .Where(x => ids.Contains(x.Id) && !x.IsDelete)
                .Select(x => new { x.Id, x.IsActive })
                .ToListAsync(cancellationToken);

            if (masters.Count != ids.Count)
                return "Instruksi peracikan yang dipilih tidak ditemukan.";

            var inactiveIds = masters.Where(x => !x.IsActive).Select(x => x.Id).ToList();
            if (inactiveIds.Count == 0) return null;

            var linkedIds = compoundId.HasValue
                ? await ActiveLinks(compoundId.Value)
                    .Select(x => x.CompoundingInstructionId)
                    .ToListAsync(cancellationToken)
                : new List<Guid>();

            return inactiveIds.All(linkedIds.Contains)
                ? null
                : "Instruksi peracikan yang dipilih sudah nonaktif dan tidak dapat dipakai untuk resep baru.";
        }

        /// <summary>
        /// Menyiapkan sinkronisasi baris penghubung racikan resep dan mengembalikan susunan aktif akhir
        /// (snapshot, urut Sequence) untuk teks kompatibilitas. <c>null</c> bila <paramref name="requests"/> null.
        /// </summary>
        public async Task<List<PrescriptionCompoundInstructionResponse>?> ApplyAsync(
            Guid compoundId,
            bool isNewCompound,
            List<PrescriptionCompoundInstructionRequest>? requests,
            Guid actorUserId,
            DateTime now,
            CancellationToken cancellationToken = default)
        {
            if (requests == null) return null;

            var ordered = requests.OrderBy(x => x.Sequence).ToList();

            List<PhmPrescriptionCompoundInstruction> existing = isNewCompound
                ? new()
                : await ActiveLinks(compoundId).ToListAsync(cancellationToken);

            var requestedIds = ordered.Select(x => x.CompoundingInstructionId).ToHashSet();
            foreach (var link in existing.Where(x => !requestedIds.Contains(x.CompoundingInstructionId)))
            {
                link.IsDelete = true;
                link.DeleteDateTime = now;
                link.DeleteBy = actorUserId;
            }

            var newIds = ordered
                .Select(x => x.CompoundingInstructionId)
                .Where(id => existing.All(e => e.CompoundingInstructionId != id))
                .ToList();
            var masters = await ResolveMastersAsync(newIds, cancellationToken);

            var result = new List<PrescriptionCompoundInstructionResponse>();
            for (var index = 0; index < ordered.Count; index++)
            {
                var sequence = index + 1;
                var instructionId = ordered[index].CompoundingInstructionId;
                var link = existing.FirstOrDefault(x => x.CompoundingInstructionId == instructionId);

                if (link != null)
                {
                    // Snapshot dipertahankan; hanya urutan yang mengikuti susunan terbaru.
                    if (link.Sequence != sequence)
                    {
                        link.Sequence = sequence;
                        link.UpdateDateTime = now;
                        link.UpdateBy = actorUserId;
                    }
                }
                else
                {
                    var master = masters[instructionId];
                    link = new PhmPrescriptionCompoundInstruction
                    {
                        Id = Guid.NewGuid(),
                        PrescriptionCompoundId = compoundId,
                        CompoundingInstructionId = instructionId,
                        LatinCodeSnapshot = master.LatinCode,
                        InstructionNameSnapshot = master.Name,
                        DescriptionSnapshot = master.Description,
                        Sequence = sequence,
                        CreateDateTime = now,
                        CreateBy = actorUserId,
                        IsDelete = false,
                        IsCancel = false
                    };
                    _dbContext.PhmPrescriptionCompoundInstructions.Add(link);
                }

                result.Add(ToResponse(link, isMasterActive: true));
            }

            return result;
        }

        /// <summary>
        /// Membaca instruksi terstruktur aktif per racikan resep dari snapshot. Bila tabel belum dimigrasi,
        /// mengembalikan <c>Available = false</c> dan daftar kosong, supaya layar resep tetap terbuka.
        /// Jangan dipanggil di dalam transaksi tulis (galat schema membatalkan transaksi PostgreSQL).
        /// </summary>
        public async Task<(bool Available, Dictionary<Guid, List<PrescriptionCompoundInstructionResponse>> ByCompound)>
            LoadAsync(IReadOnlyCollection<Guid> compoundIds, CancellationToken cancellationToken = default)
        {
            var result = new Dictionary<Guid, List<PrescriptionCompoundInstructionResponse>>();
            if (compoundIds.Count == 0) return (true, result);

            try
            {
                var rows = await _dbContext.PhmPrescriptionCompoundInstructions.AsNoTracking()
                    .Where(x => compoundIds.Contains(x.PrescriptionCompoundId) && !x.IsDelete)
                    .OrderBy(x => x.Sequence)
                    .ThenBy(x => x.CreateDateTime)
                    .Select(x => new
                    {
                        x.PrescriptionCompoundId,
                        Response = new PrescriptionCompoundInstructionResponse
                        {
                            Id = x.Id,
                            CompoundingInstructionId = x.CompoundingInstructionId,
                            LatinCodeSnapshot = x.LatinCodeSnapshot,
                            InstructionNameSnapshot = x.InstructionNameSnapshot,
                            DescriptionSnapshot = x.DescriptionSnapshot,
                            Sequence = x.Sequence,
                            IsMasterActive = x.CompoundingInstruction != null &&
                                             x.CompoundingInstruction.IsActive &&
                                             !x.CompoundingInstruction.IsDelete
                        }
                    })
                    .ToListAsync(cancellationToken);

                foreach (var row in rows) Append(result, row.PrescriptionCompoundId, row.Response);
                return (true, result);
            }
            catch (Exception ex) when (MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return (false, result);
            }
        }

        /// <summary>
        /// Instruksi template per racikan template, dengan nilai master TERKINI (template bukan dokumen historis).
        /// <paramref name="guarded"/> = tangkap tabel belum dimigrasi (hanya untuk bacaan di luar transaksi).
        /// </summary>
        public async Task<(bool Available, Dictionary<Guid, List<PrescriptionCompoundInstructionResponse>> ByCompound)>
            LoadTemplateAsync(IReadOnlyCollection<Guid> templateCompoundIds, bool guarded, CancellationToken cancellationToken = default)
        {
            var result = new Dictionary<Guid, List<PrescriptionCompoundInstructionResponse>>();
            if (templateCompoundIds.Count == 0) return (true, result);

            try
            {
                var rows = await _dbContext.PhmPrescriptionTemplateCompoundInstructions.AsNoTracking()
                    .Where(x => templateCompoundIds.Contains(x.PrescriptionTemplateCompoundId) && !x.IsDelete)
                    .OrderBy(x => x.Sequence)
                    .Select(x => new
                    {
                        x.PrescriptionTemplateCompoundId,
                        Response = new PrescriptionCompoundInstructionResponse
                        {
                            Id = x.Id,
                            CompoundingInstructionId = x.CompoundingInstructionId,
                            LatinCodeSnapshot = x.CompoundingInstruction != null ? x.CompoundingInstruction.LatinCode : null,
                            InstructionNameSnapshot = x.CompoundingInstruction != null ? x.CompoundingInstruction.InstructionName : string.Empty,
                            DescriptionSnapshot = x.CompoundingInstruction != null ? x.CompoundingInstruction.Description : null,
                            Sequence = x.Sequence,
                            IsMasterActive = x.CompoundingInstruction != null &&
                                             x.CompoundingInstruction.IsActive &&
                                             !x.CompoundingInstruction.IsDelete
                        }
                    })
                    .ToListAsync(cancellationToken);

                foreach (var row in rows) Append(result, row.PrescriptionTemplateCompoundId, row.Response);
                return (true, result);
            }
            catch (Exception ex) when (guarded && MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return (false, result);
            }
        }

        /// <summary>Nilai master (untuk snapshot atau teks kompatibilitas template).</summary>
        public async Task<Dictionary<Guid, (string? LatinCode, string Name, string? Description)>> ResolveMastersAsync(
            IReadOnlyCollection<Guid> ids,
            CancellationToken cancellationToken = default)
        {
            if (ids.Count == 0) return new();
            return (await _dbContext.MstCompoundingInstructions.AsNoTracking()
                    .Where(x => ids.Contains(x.Id))
                    .Select(x => new { x.Id, x.LatinCode, x.InstructionName, x.Description })
                    .ToListAsync(cancellationToken))
                .ToDictionary(x => x.Id, x => (x.LatinCode, x.InstructionName, x.Description));
        }

        /// <summary>Teks satu instruksi: "LatinCode — Nama", atau nama saja.</summary>
        public static string FormatInstruction(string? latinCode, string name)
            => string.IsNullOrWhiteSpace(latinCode) ? name.Trim() : $"{latinCode.Trim()} — {name.Trim()}";

        /// <summary>
        /// Teks gabungan untuk kolom <c>CompoundingInstruction</c> (FIN-24). <c>null</c> bila tidak ada isi.
        /// Panjang hasil diperiksa pemanggil dengan <see cref="IsLegacyTextTooLong"/>; teks tidak pernah dipotong
        /// diam-diam supaya catatan manual tidak hilang.
        /// </summary>
        public static string? ComposeLegacyText(
            IEnumerable<PrescriptionCompoundInstructionResponse> instructions,
            string? manualNote)
        {
            var parts = instructions
                .OrderBy(x => x.Sequence)
                .Select(x => FormatInstruction(x.LatinCodeSnapshot, x.InstructionNameSnapshot))
                .ToList();
            var note = manualNote?.Trim();
            if (parts.Count > 0 && !string.IsNullOrEmpty(note))
            {
                // Pengaman dual-write: catatan yang sudah diawali teks instruksi yang sama tidak digandakan.
                var prefix = string.Join(Separator, parts);
                if (note == prefix) note = null;
                else if (note.StartsWith(prefix + Separator, StringComparison.Ordinal))
                    note = note[(prefix.Length + Separator.Length)..].Trim();
            }
            if (!string.IsNullOrEmpty(note)) parts.Add(note);
            return parts.Count == 0 ? null : string.Join(Separator, parts);
        }

        public static bool IsLegacyTextTooLong(string? text) => (text?.Length ?? 0) > MaxLegacyTextLength;

        public const string LegacyTextTooLongMessage =
            "Instruksi peracikan dan catatan peracikan terlalu panjang (gabungan maksimal 1000 karakter). Persingkat catatan.";

        /// <summary>
        /// Mengembalikan catatan manual dari teks gabungan. Bila awalan instruksi terstruktur tidak cocok persis,
        /// seluruh teks dikembalikan (tidak ada informasi yang dibuang).
        /// </summary>
        public static string? ExtractManualNote(
            string? storedText,
            IReadOnlyCollection<PrescriptionCompoundInstructionResponse> instructions)
            => TryExtractManualNote(storedText, instructions, out var note) ? note : storedText;

        /// <summary>
        /// True bila teks cocok dengan susunan instruksi (catatan manual dikembalikan lewat <paramref name="manualNote"/>),
        /// atau tidak ada instruksi terstruktur. False = teks tidak lagi sesuai susunan (nama master berubah atau
        /// teks diubah aplikasi lama); pemanggil sebaiknya mempertahankan teks apa adanya.
        /// </summary>
        public static bool TryExtractManualNote(
            string? storedText,
            IReadOnlyCollection<PrescriptionCompoundInstructionResponse> instructions,
            out string? manualNote)
        {
            manualNote = storedText;
            if (string.IsNullOrWhiteSpace(storedText) || instructions.Count == 0) return true;

            var prefix = ComposeLegacyText(instructions, null) ?? string.Empty;
            var text = storedText.Trim();
            if (text == prefix) { manualNote = null; return true; }
            if (text.StartsWith(prefix + Separator, StringComparison.Ordinal))
            {
                manualNote = text[(prefix.Length + Separator.Length)..].Trim();
                return true;
            }
            return false;
        }

        private static PrescriptionCompoundInstructionResponse ToResponse(PhmPrescriptionCompoundInstruction x, bool isMasterActive)
            => new()
            {
                Id = x.Id,
                CompoundingInstructionId = x.CompoundingInstructionId,
                LatinCodeSnapshot = x.LatinCodeSnapshot,
                InstructionNameSnapshot = x.InstructionNameSnapshot,
                DescriptionSnapshot = x.DescriptionSnapshot,
                Sequence = x.Sequence,
                IsMasterActive = isMasterActive
            };

        private static void Append(
            Dictionary<Guid, List<PrescriptionCompoundInstructionResponse>> map,
            Guid key,
            PrescriptionCompoundInstructionResponse value)
        {
            if (!map.TryGetValue(key, out var list)) map[key] = list = new();
            list.Add(value);
        }

        private IQueryable<PhmPrescriptionCompoundInstruction> ActiveLinks(Guid compoundId)
            => _dbContext.PhmPrescriptionCompoundInstructions
                .Where(x => x.PrescriptionCompoundId == compoundId && !x.IsDelete);
    }
}
