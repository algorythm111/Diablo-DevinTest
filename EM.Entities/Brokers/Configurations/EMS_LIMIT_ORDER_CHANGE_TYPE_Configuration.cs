using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_LIMIT_ORDER_CHANGE_TYPE_Configuration : EntityTypeConfiguration<EMS_LIMIT_ORDER_CHANGE_TYPE>
    {
        public EMS_LIMIT_ORDER_CHANGE_TYPE_Configuration()
        {
            Property(e => e.LIMITORDERCHANGETYPEID)
                .HasPrecision(38, 0);

            Property(e => e.LIMITORDERCHANGETYPE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
