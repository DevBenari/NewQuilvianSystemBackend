using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services
{
    public interface ITravelAdvanceRequestService
    {
        Task<(List<TravelAdvanceResponseDto> Items, int TotalCount)> GetAdvancesAsync(string? status, int pageNumber, int pageSize);
        Task<TravelAdvanceResponseDto> CreateAdvanceRequestAsync(CreateTravelAdvanceRequestDto dto, Guid currentUserId, Guid currentWorkforceProfileId);
    }

    public class TravelAdvanceRequestService : ITravelAdvanceRequestService
    {
        private readonly ApplicationDbContext _context;

        public TravelAdvanceRequestService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(List<TravelAdvanceResponseDto> Items, int TotalCount)> GetAdvancesAsync(string? status, int pageNumber, int pageSize)
        {
            var query = _context.TrxTravelAdvanceRequests
                .Include(a => a.BusinessTravelRequest)
                .Where(a => a.IsActive);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(a => a.AdvanceStatus.ToLower() == status.ToLower());
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(a => a.CreateDateTime)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new TravelAdvanceResponseDto
                {
                    Id = a.Id,
                    AdvanceRequestNumber = a.AdvanceRequestNumber,
                    BusinessTravelRequestId = a.BusinessTravelRequestId,
                    TravelRequestNumber = a.BusinessTravelRequest != null ? a.BusinessTravelRequest.TravelRequestNumber : string.Empty,
                    RequestedAmount = a.RequestedAmount,
                    ApprovedAmount = a.ApprovedAmount,
                    PaidAmount = a.PaidAmount,
                    CurrencyCode = a.CurrencyCode,
                    AdvanceStatus = a.AdvanceStatus,
                    RequestDate = a.RequestDate,
                    PaidAt = a.PaidAt,
                    Notes = a.Notes
                })
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<TravelAdvanceResponseDto> CreateAdvanceRequestAsync(CreateTravelAdvanceRequestDto dto, Guid currentUserId, Guid currentWorkforceProfileId)
        {
            var travel = await _context.TrxBusinessTravelRequests.FindAsync(dto.BusinessTravelRequestId);
            if (travel == null)
            {
                throw new KeyNotFoundException("Permohonan perjalanan dinas tidak ditemukan");
            }

            if (travel.TravelStatus == BusinessTravelRequestStatuses.Cancelled || travel.TravelStatus == BusinessTravelRequestStatuses.Rejected)
            {
                throw new InvalidOperationException("Tidak dapat mengajukan uang muka untuk perjalanan dinas yang dibatalkan atau ditolak");
            }

            // VR-TRV-30 (kontrak v28, HRD-DEC-226/227): uang muka hanya untuk SPPD yang sudah disetujui lewat workflow.
            // SPPD lama berstatus "Submitted" tanpa persetujuan harus diajukan dan disetujui lebih dulu.
            if (!travel.ApprovedAt.HasValue)
            {
                throw new BusinessTravelRequestException(
                    StatusCodes.Status409Conflict,
                    "SPPD belum disetujui. Ajukan SPPD dan tunggu persetujuan sebelum mengajukan uang muka.");
            }

            // PLAN-REPAIR-048 M4: satu SPPD hanya punya satu uang muka yang berjalan. Batas 80% dihitung per pengajuan, jadi tanpa
            // penjaga ini dua pengajuan 80% mencairkan 160% dari anggaran.
            if (travel.TravelStatus != BusinessTravelRequestStatuses.Approved)
            {
                throw new BusinessTravelRequestException(
                    StatusCodes.Status409Conflict,
                    "Uang muka hanya dapat diajukan untuk SPPD yang disetujui dan belum dipertanggungjawabkan.");
            }

            var existingNumber = await _context.TrxTravelAdvanceRequests
                .Where(a => a.BusinessTravelRequestId == travel.Id && a.IsActive && !a.IsDelete && a.AdvanceStatus != "Rejected" && a.AdvanceStatus != "Cancelled")
                .Select(a => a.AdvanceRequestNumber)
                .FirstOrDefaultAsync();
            if (existingNumber != null)
            {
                throw new BusinessTravelRequestException(
                    StatusCodes.Status409Conflict,
                    $"SPPD ini sudah punya uang muka {existingNumber}. Satu SPPD hanya dapat mengajukan satu uang muka.");
            }

            // VR-TRV-02: Hard-cap maksimal 80% dari anggaran yang disetujui (HRD-DEC-189); anggaran disetujui = estimasi (HRD-DEC-226).
            var maxAllowedAdvance = travel.ApprovedBudgetAmount * 0.80m;

            if (dto.RequestedAmount > maxAllowedAdvance)
            {
                throw new InvalidOperationException(
                    $"Permohonan uang muka ({dto.RequestedAmount:N0} IDR) melebihi batas maksimal 80% dari pagu estimasi biaya disetujui ({maxAllowedAdvance:N0} IDR) sesuai aturan VR-TRV-02 & HRD-DEC-189");
            }

            var now = DateTime.UtcNow;
            var seq = await _context.TrxTravelAdvanceRequests.CountAsync() + 1;
            var advanceNumber = $"ADV/RSQ/{now:yyyy}/{now:MM}/{seq:D4}";

            var entity = new TrxTravelAdvanceRequest
            {
                Id = Guid.NewGuid(),
                BusinessTravelRequestId = dto.BusinessTravelRequestId,
                WorkforceProfileId = travel.WorkforceProfileId,
                AdvanceRequestNumber = advanceNumber,
                RequestDate = DateOnly.FromDateTime(now),
                RequestedAmount = dto.RequestedAmount,
                ApprovedAmount = 0m,
                PaidAmount = 0m,
                CurrencyCode = travel.CurrencyCode ?? "IDR",
                AdvanceStatus = "Submitted",
                SubmittedAt = now,
                SubmittedByUserId = currentUserId,
                BankAccountId = dto.BankAccountId,
                Notes = dto.Notes,
                IsActive = true,
                CreateBy = currentUserId,
                CreateDateTime = now
            };

            _context.TrxTravelAdvanceRequests.Add(entity);
            await _context.SaveChangesAsync();

            return new TravelAdvanceResponseDto
            {
                Id = entity.Id,
                AdvanceRequestNumber = entity.AdvanceRequestNumber,
                BusinessTravelRequestId = entity.BusinessTravelRequestId,
                TravelRequestNumber = travel.TravelRequestNumber,
                RequestedAmount = entity.RequestedAmount,
                ApprovedAmount = entity.ApprovedAmount,
                PaidAmount = entity.PaidAmount,
                CurrencyCode = entity.CurrencyCode,
                AdvanceStatus = entity.AdvanceStatus,
                RequestDate = entity.RequestDate,
                Notes = entity.Notes
            };
        }
    }
}
