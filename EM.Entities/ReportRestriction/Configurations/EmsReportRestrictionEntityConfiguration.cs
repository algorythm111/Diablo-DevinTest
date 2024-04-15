using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.ReportRestriction.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_REPORT_RESTRICTION_ENTITY"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsReportRestrictionEntityConfiguration : EntityTypeConfiguration<EMS_REPORT_RESTRICTION_ENTITY>
    {
        private const string DefaultTableName = "EMS_REPORT_RESTRICTION_ENTITY";
        private const string RestrictionId = "RESTRICTIONID";
        private const string RestrictionName = "RESTRICTIONNAME";
        private const string CompanyId = "COMPANYID";
        private const string IsDeleted = "ISDELETED";
        private const string LastModUserId = "LASTMODUSERID";

        public EmsReportRestrictionEntityConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.RESTRICTIONID);

            // property mapping
            Property(e => e.RESTRICTIONID)
                .HasColumnName(RestrictionId)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(e => e.RESTRICTIONNAME)
                .HasColumnName(RestrictionName)
                .IsUnicode(false)
                .IsRequired();

            Property(e => e.COMPANYID)
                .HasColumnName(CompanyId)
                .HasPrecision(38, 0);

            Property(e => e.ISDELETED)
                .HasColumnName(IsDeleted)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(e => e.LASTMODUSERID)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LASTMODUSERID);

        }
    }
}
