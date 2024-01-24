using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_COMPANY_Configuration : EntityTypeConfiguration<EMS_REPORT_COMPANY>
    {
        public EMS_REPORT_COMPANY_Configuration()
        {

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.REPORTCODE)
                .IsUnicode(false);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.IsMultiCurrencyReport)
                .HasColumnName("ISMULTICURRENCYREPORT")
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
