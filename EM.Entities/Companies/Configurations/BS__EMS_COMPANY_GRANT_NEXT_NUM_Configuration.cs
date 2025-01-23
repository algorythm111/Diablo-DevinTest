using EM.Entities.Awards;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class BS__EMS_COMPANY_GRANT_NEXT_NUM_Configuration : EntityTypeConfiguration<BS__EMS_COMPANY_GRANT_NEXT_NUM>
    {
        public BS__EMS_COMPANY_GRANT_NEXT_NUM_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.NEXTNUMBER)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
