namespace QuilvianSystemBackend.Services.Ai
{
    /// <summary>
    /// Bagian konfigurasi <c>AiSettings</c> — penyedia AI berformat Chat Completions OpenAI.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Formatnya sengaja format OpenAI: server model lokal (Ollama, vLLM) menerima bentuk yang sama,
    /// sehingga memindahkan analisis ke server rumah sakit cukup dengan mengganti
    /// <see cref="BaseUrl"/> dan <see cref="Model"/>, tanpa mengubah kode.
    /// </para>
    /// <para>
    /// <see cref="ApiKey"/> rahasia: isi lewat <c>dotnet user-secrets</c> atau variabel lingkungan
    /// <c>AiSettings__ApiKey</c>, jangan di <c>appsettings.json</c> yang di-commit. Bila
    /// <see cref="BaseUrl"/> atau <see cref="Model"/> kosong, fitur AI menjawab <c>503</c>
    /// (fail-closed) — production tanpa bagian ini tidak mengirim apa pun keluar.
    /// </para>
    /// </remarks>
    public sealed class AiSettingsOptions
    {
        public const string SectionName = "AiSettings";

        /// <summary>
        /// Alamat penyedia: alamat lengkap <c>…/chat/completions</c> atau alamat dasar <c>…/v1</c>
        /// (akhiran <c>/chat/completions</c> ditambahkan otomatis).
        /// </summary>
        public string? BaseUrl { get; set; }

        /// <summary>Kunci API. Boleh kosong untuk server model lokal yang tidak memintanya.</summary>
        public string? ApiKey { get; set; }

        /// <summary>Nama model, mis. <c>gpt-4.1-mini</c>.</summary>
        public string? Model { get; set; }

        /// <summary>Batas waktu satu panggilan, detik. Bawaan 120.</summary>
        public int TimeoutSeconds { get; set; } = 120;

        /// <summary>Gambar terbanyak dalam satu analisis radiologi. Bawaan 4.</summary>
        public int MaxRadiologyImages { get; set; } = 4;

        /// <summary>
        /// Izinkan <c>http://</c> ke host non-loopback (mis. server model lokal di LAN rumah sakit).
        /// Bawaan <c>false</c>: selain <c>localhost</c>, penyedia wajib HTTPS.
        /// </summary>
        public bool AllowInsecureHttp { get; set; }

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(BaseUrl) && !string.IsNullOrWhiteSpace(Model);

        public TimeSpan ResolveTimeout() =>
            TimeSpan.FromSeconds(TimeoutSeconds is > 0 and <= 600 ? TimeoutSeconds : 120);

        public int ResolveMaxRadiologyImages() =>
            MaxRadiologyImages is > 0 and <= 10 ? MaxRadiologyImages : 4;

        /// <summary>Alamat Chat Completions yang sah, atau <c>null</c> bila tidak dapat dipakai.</summary>
        public Uri? ResolveChatCompletionsUri()
        {
            if (!Uri.TryCreate(BaseUrl?.Trim(), UriKind.Absolute, out var uri))
                return null;

            if (uri.Scheme != Uri.UriSchemeHttps &&
                !(uri.Scheme == Uri.UriSchemeHttp && (uri.IsLoopback || AllowInsecureHttp)))
                return null;

            var path = uri.AbsolutePath.TrimEnd('/');
            if (!path.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase))
                path += "/chat/completions";

            return new UriBuilder(uri) { Path = path, Query = string.Empty, Fragment = string.Empty }.Uri;
        }
    }
}
