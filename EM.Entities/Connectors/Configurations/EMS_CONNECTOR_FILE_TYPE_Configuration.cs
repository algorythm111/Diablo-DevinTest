using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_FILE_TYPE_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_FILE_TYPE>
    {
        public EMS_CONNECTOR_FILE_TYPE_Configuration()
        {            
                Property(e => e.CONNECTORFILETYPEID)
                .HasPrecision(38, 0);
            
                Property(e => e.FORMATCODE)
                .IsUnicode(false);
            
                Property(e => e.FORMATDESCRIPTION)
                .IsUnicode(false);            
        }
    }
}
