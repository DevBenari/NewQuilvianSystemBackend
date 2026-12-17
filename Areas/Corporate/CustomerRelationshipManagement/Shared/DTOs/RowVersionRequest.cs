namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.DTOs;

/// <summary>Perintah CRM yang cukup membawa versi data yang terakhir dibaca (kontrak <c>v4</c>, <c>VAL-17</c>).</summary>
public sealed class RowVersionRequest
{
    /// <summary><c>RowVersion</c> dari detail yang terakhir dibaca. Berbeda → 409 (<c>VAL-17</c>).</summary>
    public Guid ExpectedRowVersion { get; set; }
}
