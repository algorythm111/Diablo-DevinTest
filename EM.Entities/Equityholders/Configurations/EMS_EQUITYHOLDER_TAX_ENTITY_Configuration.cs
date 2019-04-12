using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_EQUITYHOLDER_TAX_ENTITY_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER_TAX_ENTITY>
    {
        public EMS_EQUITYHOLDER_TAX_ENTITY_Configuration()
        {
            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.TAXENTITYID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
