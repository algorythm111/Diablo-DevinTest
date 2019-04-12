using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_SOFT_DELETES_Configuration : EntityTypeConfiguration<EMS_COMPANY_SOFT_DELETES>
    {
        public EMS_COMPANY_SOFT_DELETES_Configuration()
        {
            Property(e => e.COMPANYBATCHSCHEDULEID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.JOBREQUESTER)
                .IsUnicode(false);

            Property(e => e.POSTEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODSYSCONTEXT)
                .IsUnicode(false);
        }
    }
}
