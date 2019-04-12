using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_OPTION_GRANT_BROKER_CODES_Configuration : EntityTypeConfiguration<EMS_OPTION_GRANT_BROKER_CODES>
    {
        public EMS_OPTION_GRANT_BROKER_CODES_Configuration()
        {
            Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            Property(e => e.BROKERCODE1)
                .IsUnicode(false);

            Property(e => e.BROKERCODE2)
                .IsUnicode(false);

            Property(e => e.BROKERCODE3)
                .IsUnicode(false);

            Property(e => e.BROKERCODE4)
                .IsUnicode(false);

            Property(e => e.BROKERCODE5)
                .IsUnicode(false);

            Property(e => e.BROKERCODE6)
                .IsUnicode(false);

            Property(e => e.BROKERCODE7)
                .IsUnicode(false);

            Property(e => e.BROKERCODE8)
                .IsUnicode(false);

            Property(e => e.BROKERCODE9)
                .IsUnicode(false);

            Property(e => e.BROKERCODE10)
                .IsUnicode(false);

            Property(e => e.LASTMODBROKERID)
                .HasPrecision(38, 0);
        }

    }
}