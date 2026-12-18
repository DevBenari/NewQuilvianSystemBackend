namespace QuilvianSystemBackend.Attributes
{
    /// <summary>
    /// Endpoint yang tetap boleh dipanggil akun yang belum mengganti sandi awalnya (PLAN-REPAIR-042): login, sesi,
    /// logout, dan ganti sandi awal. Endpoint lain ditolak <c>InitialPasswordMiddleware</c>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class AllowInitialPasswordAttribute : Attribute
    {
    }
}
