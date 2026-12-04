using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcInspection — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcInspectionConfiguration : IEntityTypeConfiguration<PrcInspection>
    {
        public void Configure(EntityTypeBuilder<PrcInspection> builder)
        {
            builder.ToTable("PrcInspection", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcInspection_InspectionType", "\"InspectionType\" IN ('GOODS', 'SERVICE')");
                table.HasCheckConstraint("CK_PrcInspection_ServiceResult", "(\"InspectionType\" <> 'SERVICE' OR \"ServiceResult\" IS NOT NULL) AND (\"ServiceResult\" IS NULL OR \"ServiceResult\" IN ('ACCEPTED', 'ACCEPTED_WITH_NOTES', 'REJECTED'))");
                table.HasCheckConstraint("CK_PrcInspection_Status", "\"Status\" IN ('RECORDED', 'CANCELLED')");
                table.HasCheckConstraint("CK_PrcInspection_CancelReason", "\"Status\" <> 'CANCELLED' OR length(btrim(coalesce(\"CancelReason\", ''))) > 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.InspectionNumber).HasMaxLength(20).IsRequired();
            builder.Property(x => x.InspectionType).HasMaxLength(20).IsRequired();
            builder.Property(x => x.GoodsReceiptNumber).HasMaxLength(50);
            builder.Property(x => x.ServiceResult).HasMaxLength(30);
            builder.Property(x => x.Notes).HasMaxLength(1000);
            builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
            builder.Property(x => x.CancelReason).HasMaxLength(500);
            builder.Property(x => x.RowVersion).IsConcurrencyToken();

            builder.HasIndex(x => x.InspectionNumber).IsUnique().HasFilter("\"IsDelete\" = false").HasDatabaseName("IX_PrcInspection_InspectionNumber");
            builder.HasIndex(x => new { x.PackageId, x.GoodsReceiptNumber }).IsUnique().HasFilter("\"Status\" = 'RECORDED' AND \"GoodsReceiptNumber\" IS NOT NULL AND \"IsDelete\" = false").HasDatabaseName("IX_PrcInspection_GoodsReceiptPerPackage");
            builder.HasIndex(x => x.InspectorUserId);

            builder.HasOne(x => x.Contract).WithMany()
                .HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Package).WithMany()
                .HasForeignKey(x => x.PackageId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Stage).WithMany()
                .HasForeignKey(x => x.StageId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
