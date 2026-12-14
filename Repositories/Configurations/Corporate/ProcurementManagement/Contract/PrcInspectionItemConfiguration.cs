using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcInspectionItem — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcInspectionItemConfiguration : IEntityTypeConfiguration<PrcInspectionItem>
    {
        public void Configure(EntityTypeBuilder<PrcInspectionItem> builder)
        {
            builder.ToTable("PrcInspectionItem", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcInspectionItem_Quantities", "\"ReceivedQuantity\" > 0 AND \"AcceptedQuantity\" >= 0 AND \"RejectedQuantity\" >= 0 AND \"AcceptedQuantity\" + \"RejectedQuantity\" = \"ReceivedQuantity\"");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ReceivedQuantity).HasColumnType("numeric(18,3)");
            builder.Property(x => x.AcceptedQuantity).HasColumnType("numeric(18,3)");
            builder.Property(x => x.RejectedQuantity).HasColumnType("numeric(18,3)");

            builder.HasIndex(x => new { x.InspectionId, x.ContractItemId }).IsUnique().HasFilter("\"IsDelete\" = false").HasDatabaseName("IX_PrcInspectionItem_InspectionId_ContractItemId");

            builder.HasOne(x => x.Inspection).WithMany(x => x.Items)
                .HasForeignKey(x => x.InspectionId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.ContractItem).WithMany()
                .HasForeignKey(x => x.ContractItemId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
