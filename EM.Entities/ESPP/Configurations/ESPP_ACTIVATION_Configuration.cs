using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_ACTIVATION_Configuration : EntityTypeConfiguration<ESPP_ACTIVATION>
    {
        public ESPP_ACTIVATION_Configuration()
        {

            Property(e => e.ACTIVATIONID)
            .HasPrecision(38, 0);

            Property(e => e.FROMOPID)
            .HasPrecision(38, 0);

            Property(e => e.TOOPID)
                .HasPrecision(38, 0);

            Property(e => e.FROMPPID)
                .HasPrecision(38, 0);
            
            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);

        }
    }
}
