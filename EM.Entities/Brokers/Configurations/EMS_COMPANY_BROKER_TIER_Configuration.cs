using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_COMPANY_BROKER_TIER_Configuration : EntityTypeConfiguration<EMS_COMPANY_BROKER_TIER>
    {
        public EMS_COMPANY_BROKER_TIER_Configuration()
        {
            Property(e => e.COMPANYBROKERID)
                .HasPrecision(38, 0);

            Property(e => e.TIERTYPEID)
                .HasPrecision(38, 0);


            Property(e => e.TIERSCHEDULEID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
               .HasPrecision(38, 0);

        }
    }
}
