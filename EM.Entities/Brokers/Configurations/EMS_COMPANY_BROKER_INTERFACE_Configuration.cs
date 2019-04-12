using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_COMPANY_BROKER_INTERFACE_Configuration : EntityTypeConfiguration<EMS_COMPANY_BROKER_INTERFACE>
    {
        public EMS_COMPANY_BROKER_INTERFACE_Configuration()
        {
            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTOAPPROVEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.USEBOOMIINTERFACEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.IMPORTSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXPORTSCHEDULEID)
                .HasPrecision(38, 0);
        }
    }
}
