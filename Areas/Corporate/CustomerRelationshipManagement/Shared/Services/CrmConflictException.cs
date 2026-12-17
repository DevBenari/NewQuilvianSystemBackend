namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>
/// Konflik yang dikembalikan sebagai <c>409</c> oleh controller CRM, misalnya nomor dokumen gagal
/// diterbitkan atau data sudah diubah pengguna lain. Pesan ditujukan ke pengguna, tanpa isi sensitif.
/// </summary>
public sealed class CrmConflictException : Exception
{
    public CrmConflictException(string message) : base(message)
    {
    }

    public CrmConflictException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
