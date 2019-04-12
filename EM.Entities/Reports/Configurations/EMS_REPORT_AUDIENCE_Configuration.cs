using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_AUDIENCE_Configuration : EntityTypeConfiguration<EMS_REPORT_AUDIENCE>
    {
        public EMS_REPORT_AUDIENCE_Configuration()
        {
            Property(e => e.AUDIENCEID)
                .HasPrecision(38, 0);

            Property(e => e.REPORTCODE)
                .IsUnicode(false);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.LOOKUPID)
                .HasPrecision(38, 0);
        }
    }
}
