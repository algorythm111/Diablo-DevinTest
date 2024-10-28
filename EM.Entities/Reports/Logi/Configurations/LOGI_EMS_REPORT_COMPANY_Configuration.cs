using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Logi.Configurations
{
    public class LOGI_EMS_REPORT_COMPANY_Configuration : EntityTypeConfiguration<LOGI_EMS_REPORT_COMPANY>
    {
        public LOGI_EMS_REPORT_COMPANY_Configuration()
        {

            Property(e => e.COMPANYID)
            .HasPrecision(38,0);

            Property(e => e.REPORTID)
            .HasPrecision(38, 0);

            Property(e => e.ROLEID)
            .HasPrecision(38, 0);

            Property(e => e.USERID)
            .HasPrecision(38, 0);
           
            Property(e => e.REPORTPRIVILEGESYNCHEDTOLOGI)
           .HasMaxLength(1)
           .IsFixedLength()
           .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);
            
        }
    }
}
