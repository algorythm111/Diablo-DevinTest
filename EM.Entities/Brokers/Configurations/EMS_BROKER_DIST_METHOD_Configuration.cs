using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BROKER_DIST_METHOD_Configuration : EntityTypeConfiguration<EMS_BROKER_DIST_METHOD>
    {
        public EMS_BROKER_DIST_METHOD_Configuration()
        {
            Property(e => e.BROKERDISTRIBUTIONMETHODID)
                .HasPrecision(38, 0);

            Property(e => e.BROKERDISTRIBUTIONMETHODCATEG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.BROKERDISTRIBUTIONMETHOD)
                .IsUnicode(false);
        }
    }
}
