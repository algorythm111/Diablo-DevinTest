using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Logi.Configurations
{
    public class LOGI_EMS_REPORT_Configuration : EntityTypeConfiguration<LOGI_EMS_REPORT>
    {
        public LOGI_EMS_REPORT_Configuration()
        {

            Property(e => e.REPORTID)
            .HasPrecision(38, 0);

            Property(e => e.REPORTCODE)
            .IsUnicode(false);

            Property(e => e.DUNDASREPORTID)
            .IsUnicode(false);

            Property(e => e.REPORTNAME)
            .IsUnicode(false);

            Property(e => e.ComposerDashboardId)
            .HasMaxLength(32)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.REPORTDESCRIPTION)
            .IsUnicode(false);

            Property(e => e.STOREDPROCNAME)
            .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);

            Property(e => e.TEMPTBL)
            .IsUnicode(false);

            Property(e => e.ISDELETED)
            .HasMaxLength(1)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.ISYSTEMGENERATED)
            .HasMaxLength(1)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.ISADHOCREPORT)
            .HasMaxLength(1)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.CUSTOMIZABLE)
            .HasMaxLength(1)
            .IsFixedLength()
            .IsUnicode(false);

            HasMany(e => e.LOGI_EMS_REPORT_COMPANY)
                .WithRequired(e => e.LOGI_EMS_REPORT)
                .WillCascadeOnDelete(true);

            HasMany(e => e.LOGI_EMS_REPORT_CAT_SUBCAT_MAP)
                .WithRequired(e => e.LOGI_EMS_REPORT)
                .WillCascadeOnDelete(true);

        }
    }
}
