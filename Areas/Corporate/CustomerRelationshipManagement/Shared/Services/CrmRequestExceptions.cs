namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>
/// Isian tidak sah, dikembalikan sebagai <c>400</c> oleh controller CRM (mis. <c>VAL-64</c>).
/// <see cref="Errors"/> memuat seluruh pesan per field bila lebih dari satu yang salah.
/// </summary>
public sealed class CrmValidationException : Exception
{
    public CrmValidationException(string code, string message, IReadOnlyList<CrmFieldError>? errors = null) : base(message)
    {
        Code = code;
        Errors = errors ?? [];
    }

    public string Code { get; }

    public IReadOnlyList<CrmFieldError> Errors { get; }
}

/// <summary>Satu pesan galat isian.</summary>
public sealed record CrmFieldError(string Field, string Message);

/// <summary>Data tidak ditemukan atau di luar wewenang pengguna, dikembalikan sebagai <c>404</c>.</summary>
public sealed class CrmNotFoundException : Exception
{
    public CrmNotFoundException(string message) : base(message)
    {
    }
}
