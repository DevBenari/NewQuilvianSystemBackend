using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Seeders
{
    /// <summary>
    /// Akun sistem untuk pekerjaan otomatis (job scheduler). Ber-ID tetap sehingga konfigurasi
    /// <c>HumanResource:AttendanceScheduler:SystemActorUserId</c> sama di setiap lingkungan, dan jejak audit job
    /// otomatis tercatat sebagai "Sistem Penjadwal Otomatis", bukan atas nama manusia (PLAN-REPAIR-024 putaran 3,
    /// keputusan K-01 7 Desember 2026). Akun dibuat tanpa kata sandi dan terkunci permanen sehingga tidak
    /// pernah bisa dipakai login.
    /// </summary>
    public static class SystemSchedulerAccountSeeder
    {
        public static readonly Guid SchedulerUserId = Guid.Parse("5ce0a771-0000-4000-8000-000000000001");

        private const string UserName = "sistem.penjadwal";
        private const string Email = "sistem.penjadwal@quilvian.local";
        private const string UserCode = "USR-SYSTEM-SCHEDULER";
        private const string DisplayName = "Sistem Penjadwal Otomatis";

        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var existing = await userManager.Users.FirstOrDefaultAsync(x => x.Id == SchedulerUserId);
            if (existing != null)
            {
                var changed = false;
                if (!existing.IsActive)
                {
                    existing.IsActive = true;
                    changed = true;
                }

                if (!existing.LockoutEnabled || existing.LockoutEnd != DateTimeOffset.MaxValue)
                {
                    existing.LockoutEnabled = true;
                    existing.LockoutEnd = DateTimeOffset.MaxValue;
                    changed = true;
                }

                if (changed)
                {
                    existing.UpdateDateTime = DateTime.UtcNow;
                    await userManager.UpdateAsync(existing);
                    Console.WriteLine("[Seeder] Akun sistem penjadwal dipulihkan (aktif, terkunci untuk login).");
                }

                return;
            }

            var conflicting = await userManager.FindByNameAsync(UserName) ?? await userManager.FindByEmailAsync(Email);
            if (conflicting != null)
            {
                Console.WriteLine($"[Seeder] Akun sistem penjadwal tidak dibuat: username/email '{UserName}' sudah dipakai akun lain ({conflicting.Id}).");
                return;
            }

            var user = new ApplicationUser
            {
                Id = SchedulerUserId,
                UserCode = UserCode,
                UserName = UserName,
                NormalizedUserName = UserName.ToUpperInvariant(),
                Email = Email,
                NormalizedEmail = Email.ToUpperInvariant(),
                EmailConfirmed = true,
                DisplayName = DisplayName,
                UserType = UserType.SystemUser,
                IsActive = true,
                MustChangePassword = false,
                LockoutEnabled = true,
                LockoutEnd = DateTimeOffset.MaxValue,
                CreateDateTime = DateTime.UtcNow
            };

            // Tanpa kata sandi: PasswordHash null sehingga login dengan kata sandi apa pun selalu gagal.
            var result = await userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                throw new InvalidOperationException($"Gagal membuat akun sistem penjadwal: {errors}");
            }

            Console.WriteLine("[Seeder] Akun sistem penjadwal dibuat.");
        }
    }
}
