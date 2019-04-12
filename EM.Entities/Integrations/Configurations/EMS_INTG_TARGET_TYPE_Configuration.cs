using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Integrations.Configurations
{
    public class EMS_INTG_TARGET_TYPE_Configuration : EntityTypeConfiguration<EMS_INTG_TARGET_TYPE>
    {
        public EMS_INTG_TARGET_TYPE_Configuration()
        {
            Property(e => e.INTGTARGETTYPEID)
                .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
