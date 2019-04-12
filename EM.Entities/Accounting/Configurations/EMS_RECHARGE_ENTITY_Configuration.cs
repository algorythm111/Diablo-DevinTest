using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class EMS_RECHARGE_ENTITY_Configuration : EntityTypeConfiguration<EMS_RECHARGE_ENTITY>
    {
        public EMS_RECHARGE_ENTITY_Configuration()
        {
            Property(e => e.LOOKUPID)
                .HasPrecision(38, 0);

            Property(e => e.RECHARGEELIGIGLE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
