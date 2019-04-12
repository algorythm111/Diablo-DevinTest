using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class BS__EMS_SECURITIES_AUTH_SHARES_Configuration : EntityTypeConfiguration<BS__EMS_SECURITIES_AUTH_SHARES>
    {
        public BS__EMS_SECURITIES_AUTH_SHARES_Configuration()
        {
            Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            Property(e => e.AUTHORIZEDSHARES)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.COMMENTS)
                .IsUnicode(false);
        }
    }
}
