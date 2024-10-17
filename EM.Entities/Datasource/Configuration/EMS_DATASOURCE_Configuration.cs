using EM.Entities.Datacube;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Datasource.Configuration
{
    internal class EMS_DATASOURCE_Configuration : EntityTypeConfiguration<EMS_DATASOURCE>
    {
        private const string DefaultTableName = "LOGI_EMS_DATASOURCE";
        private const string Id = "ID";
        private const string DatasourceId = "DATASOURCEID";
        private const string DatasourceName = "DATASOURCENAME";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";
        private const string UniqueDatacubeConstraintName = "LOGI_EMS_DATASOURCE_DATASOURCEID_UK";

        public EMS_DATASOURCE_Configuration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.DatasourceId }).IsUnique()
                .HasName(UniqueDatacubeConstraintName);
            //Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();
            Property(v => v.DatasourceId)
           .HasColumnName(DatasourceId)
           .HasMaxLength(32)
           .IsRequired();
            Property(v => v.DatasourceName)
           .HasColumnName(DatasourceName)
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
