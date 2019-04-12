using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_EXTRACTS_Configuration : EntityTypeConfiguration<EMS_COMPANY_EXTRACTS>
    {
        public EMS_COMPANY_EXTRACTS_Configuration()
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
