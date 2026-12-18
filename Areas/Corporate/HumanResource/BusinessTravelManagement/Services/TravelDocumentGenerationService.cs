using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services
{
    public interface ITravelDocumentGenerationService
    {
        Task<(byte[] FileBytes, string FileName, string ContentType)> GenerateTravelOrderPdfAsync(Guid travelRequestId);
    }

    public class TravelDocumentGenerationService : ITravelDocumentGenerationService
    {
        /// <summary>Surat tugas hanya terbit untuk SPPD yang sudah disetujui, termasuk yang uang mukanya cair atau sudah selesai.</summary>
        private static readonly string[] IssuableStatuses =
            { BusinessTravelRequestStatuses.Approved, "AdvancePaid", "SettlementSubmitted", "SettlementVerified", BusinessTravelRequestStatuses.Completed };

        private readonly ApplicationDbContext _context;

        public TravelDocumentGenerationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(byte[] FileBytes, string FileName, string ContentType)> GenerateTravelOrderPdfAsync(Guid travelRequestId)
        {
            var travel = await _context.TrxBusinessTravelRequests
                .Include(r => r.WorkforceProfile)
                .Include(r => r.Department)
                .Include(r => r.Position)
                .FirstOrDefaultAsync(r => r.Id == travelRequestId);

            if (travel == null) throw new KeyNotFoundException("Permohonan perjalanan dinas tidak ditemukan");

            if (!IssuableStatuses.Contains(travel.TravelStatus))
            {
                throw new InvalidOperationException("Surat tugas terbit sesudah SPPD disetujui atasan.");
            }

            // Kode keaslian surat tugas
            var barcodePayload = $"{travel.TravelRequestNumber}|{travel.WorkforceProfileId}|{travel.StartDate:yyyyMMdd}|{travel.EndDate:yyyyMMdd}";
            var barcodeHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(barcodePayload)));

            var hospitalName = await _context.MstHospitalSites.AsNoTracking()
                .Where(s => !s.IsDelete && s.IsActive)
                .OrderByDescending(s => s.IsMainSite)
                .Select(s => s.SiteName)
                .FirstOrDefaultAsync();
            var approverName = travel.ApprovedByUserId.HasValue
                ? await _context.Users.AsNoTracking()
                    .Where(u => u.Id == travel.ApprovedByUserId.Value)
                    .Select(u => u.WorkforceProfile != null ? u.WorkforceProfile.DisplayName : null)
                    .FirstOrDefaultAsync()
                : null;

            var docBytes = TravelOrderDocument.BuildPdf(new TravelOrderPdfModel(
                string.IsNullOrWhiteSpace(hospitalName) ? "Rumah Sakit" : hospitalName,
                travel.TravelRequestNumber,
                travel.WorkforceProfile?.DisplayName ?? "-",
                travel.WorkforceProfile?.ProfileCode,
                travel.Position?.PositionName,
                travel.Department?.DepartmentName,
                travel.TravelTitle,
                travel.TravelPurpose,
                travel.ActivityDescription,
                travel.Origin,
                travel.Destination,
                travel.StartDate,
                travel.EndDate,
                travel.TravelDayCount,
                travel.ApprovedBudgetAmount,
                travel.ApprovedAt,
                approverName,
                barcodeHash[..16]));
            var fileName = $"SPPD_{travel.TravelRequestNumber.Replace("/", "_")}.pdf";

            // Simpan atau update rekam dokumen fisik di TrxTravelDocument
            var existingDoc = await _context.TrxTravelDocuments
                .FirstOrDefaultAsync(d => d.BusinessTravelRequestId == travel.Id && d.DocumentType == "TravelOrder");

            if (existingDoc == null)
            {
                var doc = new TrxTravelDocument
                {
                    Id = Guid.NewGuid(),
                    BusinessTravelRequestId = travel.Id,
                    DocumentType = "TravelOrder",
                    DocumentName = $"Surat Tugas {travel.TravelRequestNumber}",
                    FileName = fileName,
                    FilePath = $"/documents/sppd/{fileName}",
                    ContentType = "application/pdf",
                    FileSizeBytes = docBytes.Length,
                    FileChecksum = barcodeHash,
                    DocumentStatus = "Verified",
                    IsRequiredDocument = true,
                    IsVerified = true,
                    VerifiedAt = DateTime.UtcNow,
                    IsActive = true,
                    CreateBy = Guid.Empty,
                    CreateDateTime = DateTime.UtcNow
                };
                _context.TrxTravelDocuments.Add(doc);
                await _context.SaveChangesAsync();
            }

            return (docBytes, fileName, "application/pdf");
        }
    }
}
