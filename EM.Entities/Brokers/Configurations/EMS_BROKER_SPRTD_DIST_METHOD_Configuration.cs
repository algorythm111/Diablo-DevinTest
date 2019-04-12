using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BROKER_SPRTD_DIST_METHOD_Configuration : EntityTypeConfiguration<EMS_BROKER_SPRTD_DIST_METHOD>
    {
        public EMS_BROKER_SPRTD_DIST_METHOD_Configuration()
        {
            Property(e => e.BROKERSPRTDDISTMETHODID)
                .HasPrecision(38, 0);

            Property(e => e.BROKERDISTRIBUTIONMETHODID)
                .HasPrecision(38, 0);

            Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.DEFAULTMETHOD)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.MAXGROSSPROCEEDS)
                .HasPrecision(38, 0);
        }
    }
}
