using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services
{
    public interface IAdvanceApprovalAndVoucherService
    {
        Task<TravelAdvanceResponseDto> ApproveAdvanceAsync(Guid advanceId, ApproveAdvanceRequestDto dto, Guid currentUserId, bool isFinanceRole);
    }

    public class AdvanceApprovalAndVoucherService : IAdvanceApprovalAndVoucherService
    {
        private readonly ApplicationDbContext _context;

        public AdvanceApprovalAndVoucherService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TravelAdvanceResponseDto> ApproveAdvanceAsync(Guid advanceId, ApproveAdvanceRequestDto dto, Guid currentUserId, bool isFinanceRole)
        {
            var advance = await _context.TrxTravelAdvanceRequests
                .Include(a => a.BusinessTravelRequest)
                .FirstOrDefaultAsync(a => a.Id == advanceId);

            if (advance == null) throw new KeyNotFoundException("Permohonan uang muka tidak ditemukan");

            if (advance.AdvanceStatus == "Paid" || advance.AdvanceStatus == "Settled" || advance.AdvanceStatus == "Rejected")
            {
                throw new InvalidOperationException($"Permohonan uang muka sudah berstatus {advance.AdvanceStatus} dan tidak dapat disetujui lagi");
            }

            // PLAN-REPAIR-048 M4 (HRD-DEC-189): dua pintu berarti dua orang yang berbeda, dan bukan pengaju atau penerima uangnya.
            if (advance.SubmittedByUserId == currentUserId ||
                await _context.Users.AnyAsync(u => u.Id == currentUserId && u.WorkforceProfileId == advance.WorkforceProfileId))
            {
                throw new InvalidOperationException("Pengaju atau penerima uang muka tidak boleh menyetujuinya sendiri.");
            }

            if (dto.ApprovedAmount > advance.RequestedAmount)
            {
                throw new InvalidOperationException($"Nominal disetujui tidak boleh melebihi yang diminta ({advance.RequestedAmount:N0} IDR).");
            }

            var now = DateTime.UtcNow;

            // HRD-DEC-189 & VR-TRV-03: Alur persetujuan 2-pintu (Atasan & Finance)
            if (!isFinanceRole)
            {
                if (advance.AdvanceStatus != "Submitted")
                {
                    throw new InvalidOperationException("Uang muka ini sudah disetujui atasan.");
                }

                // Pintu 1: Atasan Langsung
                advance.AdvanceStatus = "ManagerApproved";
                advance.ApprovedAmount = dto.ApprovedAmount;
                advance.ApprovedAt = now;
                advance.ApprovedByUserId = currentUserId;
                advance.Notes = string.IsNullOrWhiteSpace(dto.ApprovalNote) ? advance.Notes : $"{advance.Notes} [Catatan Atasan: {dto.ApprovalNote}]";
            }
            else
            {
                // Pintu 2: Finance Manager
                if (advance.AdvanceStatus != "ManagerApproved")
                {
                    throw new InvalidOperationException(advance.AdvanceStatus == "Submitted"
                        ? "Uang muka belum disetujui atasan, sehingga Keuangan belum dapat mengesahkannya."
                        : "Uang muka ini sudah disahkan Keuangan.");
                }

                if (advance.ApprovedByUserId == currentUserId)
                {
                    throw new InvalidOperationException("Pengesahan Keuangan harus dilakukan orang yang berbeda dari penyetuju pertama.");
                }

                advance.AdvanceStatus = "Approved"; // Siap dicairkan kasir
                advance.ApprovedAmount = dto.ApprovedAmount > 0 ? dto.ApprovedAmount : advance.RequestedAmount;
                advance.ApprovedAt = now;
                advance.ApprovedByUserId = currentUserId;
                advance.Notes = string.IsNullOrWhiteSpace(dto.ApprovalNote) ? advance.Notes : $"{advance.Notes} [Catatan Finance: {dto.ApprovalNote}]";

                // Menerbitkan dokumen voucher kasir cito (INT-HR-98)
                var voucherSeq = await _context.TrxTravelAdvancePayments.CountAsync() + 1;
                var voucherNumber = $"VCHR/KSR/{now:yyyy}/{now:MM}/{voucherSeq:D4}";

                var paymentVoucher = new TrxTravelAdvancePayment
                {
                    Id = Guid.NewGuid(),
                    TravelAdvanceRequestId = advance.Id,
                    PaymentNumber = voucherNumber,
                    PaymentDate = DateOnly.FromDateTime(now),
                    PaymentAmount = advance.ApprovedAmount,
                    CurrencyCode = advance.CurrencyCode,
                    PaymentStatus = "Pending",
                    Notes = $"Voucher kasir diterbitkan untuk SPPD {advance.BusinessTravelRequest?.TravelRequestNumber}",
                    IsActive = true,
                    CreateBy = currentUserId,
                    CreateDateTime = now
                };

                _context.TrxTravelAdvancePayments.Add(paymentVoucher);
            }

            advance.UpdateBy = currentUserId;
            advance.UpdateDateTime = now;

            await _context.SaveChangesAsync();

            return new TravelAdvanceResponseDto
            {
                Id = advance.Id,
                AdvanceRequestNumber = advance.AdvanceRequestNumber,
                BusinessTravelRequestId = advance.BusinessTravelRequestId,
                TravelRequestNumber = advance.BusinessTravelRequest?.TravelRequestNumber ?? string.Empty,
                RequestedAmount = advance.RequestedAmount,
                ApprovedAmount = advance.ApprovedAmount,
                PaidAmount = advance.PaidAmount,
                CurrencyCode = advance.CurrencyCode,
                AdvanceStatus = advance.AdvanceStatus,
                RequestDate = advance.RequestDate,
                Notes = advance.Notes
            };
        }
    }
}
