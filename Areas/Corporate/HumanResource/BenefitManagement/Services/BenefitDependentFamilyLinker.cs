using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services
{
    /// <summary>
    /// PLAN-REPAIR-049 M3: registrasi pasien dan kasir mengenali tanggungan lewat data keluarga pegawai (FamilyMemberId). Tanggungan
    /// yang diajukan pegawai dari Layanan Saya dulu tidak punya kaitan itu, sehingga tetap dianggap belum terdaftar walau sudah
    /// diverifikasi SDM. Pemanggil yang menyimpan perubahan.
    /// </summary>
    public static class BenefitDependentFamilyLinker
    {
        public static async Task LinkAsync(
            ApplicationDbContext dbContext, TrxEmployeeBenefitDependent dependent, Guid actorUserId, CancellationToken cancellationToken)
        {
            if (dependent.FamilyMemberId.HasValue) return;

            var nationalId = (dependent.NationalIdNumber ?? dependent.IdentityNumber)?.Trim();
            var members = await dbContext.WfpFamilyMembers
                .Where(x => x.WorkforceProfileId == dependent.WorkforceProfileId && !x.IsDelete && x.IsActive)
                .ToListAsync(cancellationToken);
            var member = string.IsNullOrWhiteSpace(nationalId)
                ? null
                : members.FirstOrDefault(x => x.IdentityNumber != null && x.IdentityNumber.Trim() == nationalId);

            if (member is null)
            {
                var isSpouse = string.Equals(dependent.RelationshipType, BenefitRelationshipCodes.Spouse, StringComparison.OrdinalIgnoreCase);
                member = new WfpFamilyMember
                {
                    Id = Guid.NewGuid(),
                    WorkforceProfileId = dependent.WorkforceProfileId,
                    Relationship = isSpouse ? "Spouse" : "Child",
                    FullName = dependent.DependentName.Trim(),
                    Gender = Enum.TryParse<Gender>(dependent.GenderSnapshot, true, out var gender) && gender != Gender.Unknown ? gender : null,
                    BirthDate = dependent.BirthDate.HasValue ? AppDateTimeHelper.UtcToLocal(dependent.BirthDate.Value).Date : null,
                    IdentityType = string.IsNullOrWhiteSpace(nationalId) ? null : "KTP",
                    IdentityNumber = string.IsNullOrWhiteSpace(nationalId) ? null : nationalId,
                    Description = "Dibuat dari tanggungan benefit yang diverifikasi SDM.",
                    IsActive = true,
                    CreateDateTime = DateTime.UtcNow,
                    CreateBy = actorUserId
                };
                dbContext.WfpFamilyMembers.Add(member);
            }

            dependent.FamilyMemberId = member.Id;
        }

        /// <summary>Menghubungkan tanggungan terverifikasi yang belum punya kaitan, dipanggil saat kepesertaannya menjadi aktif.</summary>
        public static async Task LinkVerifiedAsync(
            ApplicationDbContext dbContext, Guid enrollmentId, Guid actorUserId, CancellationToken cancellationToken)
        {
            var dependents = await dbContext.TrxEmployeeBenefitDependents
                .Where(x => !x.IsDelete && x.EmployeeBenefitEnrollmentId == enrollmentId && x.FamilyMemberId == null
                    && x.DependentStatus == EmployeeBenefitDependentStatuses.Verified)
                .ToListAsync(cancellationToken);
            foreach (var dependent in dependents)
            {
                await LinkAsync(dbContext, dependent, actorUserId, cancellationToken);
            }
        }
    }
}
