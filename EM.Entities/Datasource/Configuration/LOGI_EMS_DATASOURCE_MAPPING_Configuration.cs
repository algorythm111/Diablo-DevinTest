using EM.Entities.Datacube;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Datasource.Configuration
{
    public class LOGI_EMS_DATASOURCE_MAPPING_Configuration : EntityTypeConfiguration<LOGI_EMS_DATASOURCE_MAPPING>
    {
        private const string DefaultTableName = "LOGI_EMS_DATASOURCE_MAPPING";
        private const string Id = "ID";
        private const string DatasourceId = "DATASOURCEID";
        private const string RoleId = "ROLEID";
        private const string UserId = "USERID";
        private const string CompanyId = "COMPANYID";
        private const string SecurityLevel = "SECURITYLEVEL";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";
        private const string UniqueDatacubeConstraintName = "LOGI_EMS_DATASOURCE_MAPPING_DATASOURCEID_UK";

        public LOGI_EMS_DATASOURCE_MAPPING_Configuration(string tableName = DefaultTableName)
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
            Property(e => e.RoleId)
               .HasColumnName(RoleId)
               .HasPrecision(38, 0);
            Property(e => e.SecurityLevel)
                .HasColumnName(SecurityLevel)
                .IsRequired();
            Property(v => v.CompanyId)
                .HasColumnName(CompanyId)
                .HasPrecision(38, 0)
                .IsRequired();
            Property(v => v.UserId)
             .HasColumnName(UserId)
             .HasPrecision(38, 0);
            Property(v => v.LastModDateTime)
                .HasColumnName(LastModDateTime)
                .IsRequired();
            Property(v => v.LastModUserId)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0);

            HasRequired(e => e.BS__EMS_COMPANY)
               .WithMany()
               .HasForeignKey(e => e.CompanyId);

            HasRequired(e => e.BS__EMS_USER)
               .WithMany()
               .HasForeignKey(e => e.LastModUserId);

            HasRequired(e => e.BS__EMS_USER)
               .WithMany()
               .HasForeignKey(e => e.UserId);

            HasRequired(e => e.BS__EMS_ROLE)
              .WithMany()
              .HasForeignKey(e => e.RoleId);
        }
    }
}
