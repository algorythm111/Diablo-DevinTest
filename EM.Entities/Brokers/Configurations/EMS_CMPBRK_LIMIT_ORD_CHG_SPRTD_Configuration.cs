using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD_Configuration : EntityTypeConfiguration<EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD>
    {
        public EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD_Configuration()
        {
            Property(e => e.LIMITORDERCHANGETYPEID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYBROKERID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
