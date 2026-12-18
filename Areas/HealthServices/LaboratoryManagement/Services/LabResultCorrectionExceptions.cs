namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Keadaan tidak mengizinkan tindakan koreksi ganti nilai (<c>S6-1</c>) → <c>409</c> dengan
    /// <see cref="Code"/> yang dapat dibaca layar, mis. <c>NoChange</c> (<c>VAL-219</c>). Dipakai
    /// setelan aktivasi (<c>BE-LAB-124</c>) dan, menyusul, pengajuan serta keputusan koreksi.
    /// </summary>
    public sealed class LabResultCorrectionConflictException(string code, string message) : Exception(message)
    {
        public string Code { get; } = code;
    }

    /// <summary>Isian tidak sah pada tindakan koreksi ganti nilai → <c>422</c>.</summary>
    public sealed class LabResultCorrectionValidationException(string message) : Exception(message);

    /// <summary>
    /// Pelaku tidak berwenang atas tindakan koreksi ini → <c>403</c>: belum ditunjuk <c>LAB-VAL-*</c>
    /// (<c>VAL-211</c>) atau bukan pengaju yang menarik (<c>VAL-216</c>). Pesannya tidak memuat isi hasil.
    /// </summary>
    public sealed class LabResultCorrectionForbiddenException(string message) : Exception(message);
}
