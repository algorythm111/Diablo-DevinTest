using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_ROLE_VISIBILITY_Configuration : EntityTypeConfiguration<EMS_REPORT_ROLE_VISIBILITY>
    {
        public EMS_REPORT_ROLE_VISIBILITY_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.GROUPID)
                .HasPrecision(38, 0);

            Property(e => e.ISVISIBLE)
                .IsFixedLength()
                .IsUnicode(false);



        }
    }
}
