using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_FILE_DATATYPE_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_FILE_DATATYPE>
    {
        public EMS_CONNECTOR_FILE_DATATYPE_Configuration()
        {            
                Property(e => e.CONNECTORFILEDATATYPEID)
                .HasPrecision(38, 0);
            
                Property(e => e.DISPLAYNAME)
                .IsUnicode(false);
            
                Property(e => e.CODE)
                .IsUnicode(false);            
        }
    }
}
