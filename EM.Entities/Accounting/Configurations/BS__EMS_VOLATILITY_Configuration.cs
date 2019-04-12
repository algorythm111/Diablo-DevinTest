using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class BS__EMS_VOLATILITY_Configuration : EntityTypeConfiguration<BS__EMS_VOLATILITY>
    {
        public BS__EMS_VOLATILITY_Configuration()
        {
            Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            Property(e => e.VOLATILITYRATE)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
