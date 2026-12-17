namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services
{
    /// <summary>
    /// Menyimpan dua isian dalam satu kolom catatan yang sudah ada, supaya tidak hilang tanpa menambah kolom basis data
    /// (PLAN-REPAIR-050 M6 dan M9, keputusan 9 planning).
    /// </summary>
    /// <remarks>
    /// Lembar penilaian: <c>ManagerFeedbackNotes</c> memuat catatan atasan kedua dan umpan balik atasan langsung.
    /// Jenjang klinis: <c>CommitteeNotes</c> memuat portofolio, ringkasan logbook, dan catatan komite.
    /// </remarks>
    public static class PerformanceNotes
    {
        private const string SecondLineTag = "[Catatan atasan kedua]";
        private const string ManagerTag = "[Umpan balik atasan]";
        private const string PortfolioTag = "[Portofolio]";
        private const string LogbookTag = "[Ringkasan logbook]";
        private const string CommitteeTag = "[Catatan komite]";

        public static string? ComposeFeedback(string? managerNote, string? secondLineNote) =>
            Compose((SecondLineTag, secondLineNote), (ManagerTag, managerNote), plainWhenOnlyLast: true);

        public static (string? ManagerNote, string? SecondLineNote) SplitFeedback(string? stored)
        {
            var parts = Split(stored, SecondLineTag, ManagerTag);
            return (parts[1], parts[0]);
        }

        public static string? ComposeLadder(string? portfolio, string? logbook, string? committeeNote) =>
            Compose(new[] { (PortfolioTag, portfolio), (LogbookTag, logbook), (CommitteeTag, committeeNote) });

        public static (string? Portfolio, string? Logbook, string? CommitteeNote) SplitLadder(string? stored)
        {
            var parts = Split(stored, PortfolioTag, LogbookTag, CommitteeTag);
            return (parts[0], parts[1], parts[2]);
        }

        private static string? Compose((string Tag, string? Text) first, (string Tag, string? Text) last, bool plainWhenOnlyLast)
        {
            // Umpan balik tanpa catatan atasan kedua tetap disimpan apa adanya, sama dengan data lama.
            if (plainWhenOnlyLast && string.IsNullOrWhiteSpace(first.Text)) return string.IsNullOrWhiteSpace(last.Text) ? null : last.Text.Trim();
            return Compose(new[] { first, last });
        }

        private static string? Compose(IEnumerable<(string Tag, string? Text)> parts)
        {
            var lines = parts.Where(x => !string.IsNullOrWhiteSpace(x.Text)).Select(x => $"{x.Tag}\n{x.Text!.Trim()}").ToList();
            return lines.Count == 0 ? null : string.Join("\n\n", lines);
        }

        /// <summary>Teks tanpa penanda (data lama) dianggap milik bagian terakhir.</summary>
        private static string?[] Split(string? stored, params string[] tags)
        {
            var result = new string?[tags.Length];
            if (string.IsNullOrWhiteSpace(stored)) return result;

            var text = stored.Replace("\r\n", "\n");
            var marks = tags
                .Select((tag, index) => (index, tag, start: text.StartsWith(tag + "\n", StringComparison.Ordinal) ? 0 : text.IndexOf("\n\n" + tag + "\n", StringComparison.Ordinal)))
                .Where(x => x.start >= 0)
                .OrderBy(x => x.start)
                .ToList();
            if (marks.Count == 0 || marks[0].start > 0)
            {
                result[^1] = text.Trim();
                return result;
            }

            for (var i = 0; i < marks.Count; i++)
            {
                var from = text.IndexOf(marks[i].tag, marks[i].start, StringComparison.Ordinal) + marks[i].tag.Length;
                var to = i + 1 < marks.Count ? marks[i + 1].start : text.Length;
                var value = text[from..to].Trim();
                result[marks[i].index] = value.Length == 0 ? null : value;
            }

            return result;
        }
    }
}
