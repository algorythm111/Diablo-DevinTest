using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Integrations.Configurations
{
    public class EMS_INTG_TYPE_Configuration : EntityTypeConfiguration<EMS_INTG_TYPE>
    {
        public EMS_INTG_TYPE_Configuration()
        {
            Property(e => e.INTGTYPEID)
                .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
