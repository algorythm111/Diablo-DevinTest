using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Datacube.Configuration
{
    public class LOGI_EMS_DATACUBE_Configuration : EntityTypeConfiguration<EMS_DATACUBE>
    {
        private const string DefaultTableName = "LOGI_EMS_DATACUBE";
        private const string Id = "ID";
        private const string DatacubeId = "DATACUBEID";
        private const string DatacubeName = "DATACUBENAME";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";
        private const string UniqueDatacubeConstraintName = "LOGI_EMS_DATACUBE_DATACUBEID_UK";
        public LOGI_EMS_DATACUBE_Configuration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.DatacubeId }).IsUnique()
                .HasName(UniqueDatacubeConstraintName);
            //Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();
            Property(v => v.DatacubeId)
           .HasColumnName(DatacubeId)
           .IsRequired();
            Property(v => v.DatacubeName)
           .HasColumnName(DatacubeName)
           .HasMaxLength(100);
            Property(v => v.LastModDateTime)
                .HasColumnName(LastModDateTime)
                .IsRequired();
            Property(v => v.LastModUserId)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0);

            HasRequired(e => e.BS__EMS_USER)
             .WithMany()
             .HasForeignKey(e => e.LastModUserId)
             .WillCascadeOnDelete(false);
        }
    }
}
