using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class CDI_CACHE_CONTROL_Configuration : EntityTypeConfiguration<CDI_CACHE_CONTROL>
    {
        public CDI_CACHE_CONTROL_Configuration()
        {
            
                Property(e => e.CACHECONTROLID)
                .HasPrecision(38, 0);

            
                Property(e => e.TABLENAME)
                .IsUnicode(false);

            
                Property(e => e.BROKERINTERFACE)
                .IsUnicode(false);

            
                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.STATUSCODE)
                .IsUnicode(false);

            
                Property(e => e.NUMBEROFRECORDS)
                .HasPrecision(38, 0);

            
                Property(e => e.CONNECTORID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
