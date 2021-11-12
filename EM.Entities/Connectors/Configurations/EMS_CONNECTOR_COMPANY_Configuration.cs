using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_COMPANY_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_COMPANY>
    {
        public EMS_CONNECTOR_COMPANY_Configuration()
        {
            
                Property(e => e.CONNECTORCOMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.CONNECTORID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.ENABLED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.AUTOAPPROVEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.IMPORTSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXPORTSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.RELEASELOOKBACKDAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.RELEASELOOKFORWARDDAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.CONNECTORCLIENTID)
                .IsUnicode(false);

            
                Property(e => e.INIMPLEMENTATION)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FILENAMEPREFIX)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

                Property(e => e.BOFALEPNUMBER)
                .IsUnicode(false);
        }
    }
}
