using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_ONLINE_TEXT_PURPOSE_Configuration : EntityTypeConfiguration<EMS_ONLINE_TEXT_PURPOSE>
    {
        public EMS_ONLINE_TEXT_PURPOSE_Configuration()
        {
            Property(e => e.ONLINETEXTPURPOSEID)
                .HasPrecision(38, 0);

            Property(e => e.ONLINETEXTPURPOSE)
                .IsUnicode(false);

            Property(e => e.ONLINETEXTPURPOSECODE)
                .IsUnicode(false);
        }
    }
}
