using System.Reflection;
using System.Text.RegularExpressions;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Tests.Crm;

/// <summary>
/// <c>AT-75</c> (<c>FR-CRM-246</c>, <c>CRM-DEC-056</c>): tidak ada properti respons CRM bernama atau
/// bertipe isi klinis maupun tagihan. Dibuat di <c>BE-CRM-102</c>; setiap task yang menambah DTO respons
/// CRM wajib lulus uji ini (roadmap catatan 7). Isi unduhan Excel diuji task laporan.
///
/// <para>
/// Yang dipindai: setiap tipe publik di bawah namespace CRM yang berada di namespace <c>.DTOs</c> atau
/// bernama <c>*Response</c> dan bukan model entity, beserta tipe properti bersarangnya (koleksi, nullable, generik) selama
/// tipe itu milik <c>QuilvianSystemBackend</c>.
/// </para>
/// </summary>
public class At75ResponsePrivacyScanTests
{
    private const string CrmNamespace = "QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement";

    [Fact]
    public void AT75_seluruh_DTO_respons_CRM_bebas_isi_klinis_dan_tagihan()
    {
        var types = ResponsePrivacyScanner.CrmResponseTypes(typeof(CrmPatientSummaryResponse).Assembly, CrmNamespace);

        Assert.Contains(typeof(CrmPatientSummaryResponse), types);
        Assert.DoesNotContain(types, t => typeof(IdentityModel).IsAssignableFrom(t));
        var violations = ResponsePrivacyScanner.Scan(types);
        Assert.True(violations.Count == 0, "Pelanggaran AT-75:\n" + string.Join("\n", violations));
    }

    [Fact]
    public void AT75_kontrol_negatif_pemindai_menangkap_setiap_jenis_pelanggaran()
    {
        var violations = ResponsePrivacyScanner.Scan([typeof(ZzzBadCrmResponse)]);

        foreach (var expected in new[]
                 {
                     "ZzzBadCrmResponse.ChiefComplaint",
                     "ZzzBadCrmResponse.Notes",
                     "ZzzBadCrmResponse.PrimaryDiagnosisName",
                     "ZzzBadCrmResponse.Icd10Code",
                     "ZzzBadCrmResponse.BillAmount",
                     "ZzzBadCrmResponse.Tariff",
                     "ZzzBadCrmResponse.LabResultText",
                     "ZzzBadCrmResponse.Patient",
                     "ZzzBadNestedItem.PrescriptionText",
                     "ZzzBadNestedItem.ProcedureCode"
                 })
        {
            Assert.Contains(violations, v => v.StartsWith(expected + " ", StringComparison.Ordinal));
        }

        // Kata yang mirip tetapi sah tidak boleh tertangkap (cegah positif palsu).
        Assert.DoesNotContain(violations, v => v.Contains(".DischargeType ", StringComparison.Ordinal));
        Assert.DoesNotContain(violations, v => v.Contains(".PostDischargeCallDay ", StringComparison.Ordinal));
        Assert.DoesNotContain(violations, v => v.Contains(".NeedsContactUpdateNote ", StringComparison.Ordinal));
        Assert.DoesNotContain(violations, v => v.Contains(".SurveyScore ", StringComparison.Ordinal));
    }

    // ------------------------------------------------------------------
    // Kontrol negatif. Sengaja di luar namespace CRM supaya tidak ikut uji utama.
    // ------------------------------------------------------------------

    public sealed class ZzzBadCrmResponse
    {
        public string? ChiefComplaint { get; set; }
        public string? Notes { get; set; }
        public string? PrimaryDiagnosisName { get; set; }
        public string? Icd10Code { get; set; }
        public decimal BillAmount { get; set; }
        public decimal? Tariff { get; set; }
        public string? LabResultText { get; set; }
        public MstPatient? Patient { get; set; }
        public List<ZzzBadNestedItem> Items { get; set; } = [];

        public string? DischargeType { get; set; }
        public int PostDischargeCallDay { get; set; }
        public string? NeedsContactUpdateNote { get; set; }
        public decimal SurveyScore { get; set; }
    }

    public sealed class ZzzBadNestedItem
    {
        public string? PrescriptionText { get; set; }
        public string? ProcedureCode { get; set; }
    }
}

/// <summary>Pemindai privasi DTO respons (<c>AT-75</c>).</summary>
public static partial class ResponsePrivacyScanner
{
    /// <summary>Nama properti yang dilarang utuh.</summary>
    private static readonly HashSet<string> ForbiddenExactNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "Notes", "ChiefComplaint"
    };

    /// <summary>Kata PascalCase yang dilarang di mana pun dalam nama properti.</summary>
    private static readonly HashSet<string> ForbiddenWords = new(StringComparer.OrdinalIgnoreCase)
    {
        // Klinis
        "Diagnosis", "Diagnoses", "Diagnostic", "Icd", "Icd9", "Icd10", "Procedure", "Procedures",
        "Tindakan", "Prescription", "Prescriptions", "Resep", "Medication", "Medications",
        "Anamnesis", "Soap", "Allergy", "Allergies", "Vital", "Vitals", "Therapy",
        // Tagihan
        "Bill", "Billing", "Bills", "Invoice", "Invoices", "Tariff", "Tarif", "Tagihan",
        "Charge", "Charges", "Receivable", "Outstanding"
    };

    /// <summary>Gabungan dua kata berurutan yang dilarang (hasil pemeriksaan, catatan klinis).</summary>
    private static readonly HashSet<string> ForbiddenWordPairs = new(StringComparer.OrdinalIgnoreCase)
    {
        "LabResult", "ExamResult", "TestResult", "RadiologyResult", "ClinicalResult", "ClinicalNote",
        "ClinicalNotes", "ChiefComplaint", "MedicalNote", "MedicalNotes"
    };

    /// <summary>Namespace tipe properti yang menandakan data klinis atau tagihan.</summary>
    private static readonly string[] ForbiddenTypeNamespaces =
    [
        ".ClinicalManagement", ".Billing", ".Pharmacy", ".LaboratoryManagement", ".RadiologyManagement",
        ".MedicalRecordManagement", ".DiagnosticImaging"
    ];

    public static IReadOnlyList<Type> CrmResponseTypes(Assembly assembly, string crmNamespace) =>
        assembly.GetTypes()
            .Where(t => t is { IsPublic: true, IsClass: true } &&
                        t.Namespace is not null &&
                        t.Namespace.StartsWith(crmNamespace, StringComparison.Ordinal) &&
                        // Model entity bernama *Response (CrmSurveyResponse, CrmServiceComplaintResponse) bukan DTO.
                        !typeof(IdentityModel).IsAssignableFrom(t) &&
                        (t.Namespace.Contains(".DTOs", StringComparison.Ordinal) || t.Name.EndsWith("Response", StringComparison.Ordinal)))
            .OrderBy(t => t.FullName)
            .ToList();

    public static List<string> Scan(IEnumerable<Type> roots)
    {
        var violations = new List<string>();
        var visited = new HashSet<Type>();
        var queue = new Queue<Type>(roots);

        while (queue.Count > 0)
        {
            var type = queue.Dequeue();
            if (!visited.Add(type))
            {
                continue;
            }

            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var where = $"{type.Name}.{property.Name}";

                if (IsForbiddenName(property.Name, out var why))
                {
                    violations.Add($"{where} (nama: {why})");
                }

                foreach (var candidate in Unwrap(property.PropertyType))
                {
                    if (typeof(IdentityModel).IsAssignableFrom(candidate))
                    {
                        violations.Add($"{where} (tipe entity {candidate.Name}; respons wajib DTO)");
                        continue;
                    }

                    var ns = candidate.Namespace ?? string.Empty;
                    if (ForbiddenTypeNamespaces.Any(x => ns.Contains(x, StringComparison.Ordinal)))
                    {
                        violations.Add($"{where} (tipe {candidate.FullName} dari modul klinis/tagihan)");
                        continue;
                    }

                    if (ns.StartsWith("QuilvianSystemBackend", StringComparison.Ordinal) && candidate.IsClass)
                    {
                        queue.Enqueue(candidate);
                    }
                }
            }
        }

        return violations;
    }

    private static bool IsForbiddenName(string name, out string reason)
    {
        if (ForbiddenExactNames.Contains(name))
        {
            reason = name;
            return true;
        }

        var words = Words().Matches(name).Select(m => m.Value).ToList();
        var word = words.FirstOrDefault(ForbiddenWords.Contains);
        if (word is not null)
        {
            reason = word;
            return true;
        }

        for (var i = 0; i + 1 < words.Count; i++)
        {
            var pair = words[i] + words[i + 1];
            if (ForbiddenWordPairs.Contains(pair))
            {
                reason = pair;
                return true;
            }
        }

        reason = string.Empty;
        return false;
    }

    /// <summary>Tipe di balik nullable, larik, dan argumen generik (List, Dictionary, PagedResult).</summary>
    private static IEnumerable<Type> Unwrap(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        if (underlying is not null)
        {
            foreach (var t in Unwrap(underlying)) yield return t;
            yield break;
        }

        if (type.IsArray)
        {
            foreach (var t in Unwrap(type.GetElementType()!)) yield return t;
            yield break;
        }

        if (type.IsGenericType)
        {
            if (type.Namespace?.StartsWith("QuilvianSystemBackend", StringComparison.Ordinal) == true)
            {
                yield return type;
            }

            foreach (var argument in type.GetGenericArguments())
            {
                foreach (var t in Unwrap(argument)) yield return t;
            }

            yield break;
        }

        yield return type;
    }

    /// <summary>Kata PascalCase: huruf besar diikuti huruf kecil, deret huruf besar, atau deret angka.</summary>
    [GeneratedRegex("[A-Z][a-z]+|[A-Z]+(?![a-z])|[0-9]+|[a-z]+", RegexOptions.CultureInvariant)]
    private static partial Regex Words();
}
