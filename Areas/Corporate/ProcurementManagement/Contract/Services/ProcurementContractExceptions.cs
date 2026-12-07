namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;

// =====================================================================================
// Pengecualian sub-modul Kontrak & Pelaksanaan (BE-PBJ-KP-004; PBJ-KP-API 1.0, PBJ-KP-VAL 1.0). Controller Contract
// memetakannya ke kode HTTP: 400 isian salah, 403 mengubah nilai tanpa izin harga, 409 status/data basi/bentrok, 422 aturan
// bisnis. Kode errors.code mengikuti PBJ-KP-VAL 1.0.
// =====================================================================================

/// <summary>Aturan bisnis menolak (422). Contoh: Σ termin Rp 40.000.000 untuk kontrak Rp 41.250.000 → <c>PBJ-VAL-166</c>.</summary>
public sealed class ProcurementContractValidationException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

/// <summary>
/// Status tidak mengizinkan, data basi, atau bentrok (409). Contoh: paket PKT-000014 sudah punya SPK-000004 →
/// <c>PBJ-VAL-162</c>.
/// </summary>
public sealed class ProcurementContractConflictException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

/// <summary>Isian tidak lengkap atau tidak sah bentuknya (400). Contoh: nomor tahap ganda.</summary>
public sealed class ProcurementContractBadRequestException(string message) : Exception(message);

/// <summary>
/// Kewenangan yang melekat pada data menolak (403). Contoh: pengguna tanpa <c>ProcurementContract : ReadPrice</c> mengisi
/// nilai termin (PBJ-KP-VAL 1.0 bagian 2, pola <c>BE-PBJ-PS-007</c> D-3) — tanpa kode; pencatat kontrak mencatat pemeriksaan
/// kontraknya sendiri → <c>PBJ-VAL-171</c> (PBJ-DEC-122).
/// </summary>
public sealed class ProcurementContractForbiddenException(string message, string? code = null) : Exception(message)
{
    public string? Code { get; } = code;
}
