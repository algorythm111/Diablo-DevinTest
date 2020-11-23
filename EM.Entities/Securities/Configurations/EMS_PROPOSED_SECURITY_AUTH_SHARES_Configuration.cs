using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class EMS_PROPOSED_SECURITY_AUTH_SHARES_Configuration : EntityTypeConfiguration<EMS_PROPOSED_SECURITY_AUTH_SHARES>
    {
        public EMS_PROPOSED_SECURITY_AUTH_SHARES_Configuration()
        {
            Property(e => e.PROPOSEDSECURITYID)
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

            HasRequired(e => e.EMS_PROPOSED_SECURITIES)
                .WithMany()
                .HasForeignKey(e => e.PROPOSEDSECURITYID)
                .WillCascadeOnDelete();
        }
    }
}
