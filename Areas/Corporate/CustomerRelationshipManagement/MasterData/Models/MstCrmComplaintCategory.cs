using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;

/// <summary>
/// Kategori pengaduan (<c>erd/data-dictionary.md</c> revisi 2, <c>G-06</c>, BE-CRM-101).
/// Tanpa kolom urutan tampilan: daftar diurutkan menurut nama (keputusan Yoga Aji Pratama 2026-12-16,
/// kontrak engineering melarang <c>SortOrder</c> presentasi yang dipersistensi).
/// </summary>
[Table("MstCrmComplaintCategory", Schema = "public")]
public class MstCrmComplaintCategory : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Kode huruf besar, unik di antara baris yang belum dihapus. Contoh <c>PLY</c>.</summary>
    public string CategoryCode { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>Kategori nonaktif tidak bisa dipilih untuk pengaduan baru.</summary>
    public bool IsActive { get; set; } = true;
}
