namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Enums
{
    public enum DoctorServiceRuleType
    {
        GeneralService = 1,
        Consultation = 2,
        Procedure = 3,
        TariffCategory = 4,
        Tariff = 5,
        MedicalCheckup = 6,
        Telemedicine = 7,

        /// <summary>
        /// Visite dokter rawat inap (<c>MF-DEC-028</c>). Menentukan tarif yang ditagihkan per visite
        /// untuk dokter dan kelas pasien; bukan aturan pendaftaran dan bukan persentase jasa.
        /// </summary>
        Visit = 8
    }
}
