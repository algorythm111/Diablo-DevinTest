using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RSU_DEFERRAL_Configuration : EntityTypeConfiguration<EMS_RSU_DEFERRAL>
    {
        public EMS_RSU_DEFERRAL_Configuration()
        {
            Property(e => e.RSUDEFERRALID)
                .HasPrecision(38, 0);

            Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            Property(e => e.SHARESDEFERRED)
                .HasPrecision(38, 0);

            Property(e => e.SECURITYISSUEID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.DESHARESDEFERRED)
                .HasPrecision(38, 0);
        }
    }
}
