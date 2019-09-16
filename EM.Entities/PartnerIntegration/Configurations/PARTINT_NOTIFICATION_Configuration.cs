using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.PartnerIntegration.Configurations
{
    public class PARTINT_NOTIFICATION_Configuration : EntityTypeConfiguration<PARTINT_NOTIFICATION>
    {
        public PARTINT_NOTIFICATION_Configuration()
        {
            Property(e => e.PARTINTNOTIFICATIONID)
                .HasPrecision(38, 0);

            Property(e => e.TYPETEMPLATEID)
                .HasPrecision(38, 0);

            Property(e => e.PARTNERID)
                .HasPrecision(38, 0);

            HasMany(e => e.PARTINT_NOTIFICATION_SCHEDULE)
                .WithRequired(e => e.PARTINT_NOTIFICATION)
                .WillCascadeOnDelete(true);
        }
    }
}
