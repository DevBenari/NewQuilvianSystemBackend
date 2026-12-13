namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Enums
{
    /// <summary>
    /// Aturan pembulatan unit tagih berbasis waktu — dipakai tarif komponen operasi per jam
    /// (<c>MstTariff.ChargeRounding</c>, <c>episode-rawat-inap</c> kontrak <c>0.10.0</c>).
    /// </summary>
    /// <remarks>
    /// Contoh: sewa kamar operasi per jam dipakai 2 jam 10 menit. <see cref="CeilingWholeUnit"/>
    /// menagih 3 jam; <see cref="Proportional"/> menagih 2,17 jam.
    /// </remarks>
    public enum MstEquipmentRoundingRule
    {
        /// <summary>Dibulatkan ke atas ke unit utuh. Bawaan.</summary>
        CeilingWholeUnit = 1,

        /// <summary>Proporsional sesuai lama pemakaian.</summary>
        Proportional = 2
    }
}
