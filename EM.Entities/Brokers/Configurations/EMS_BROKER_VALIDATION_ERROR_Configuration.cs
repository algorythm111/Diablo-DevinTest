using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BROKER_VALIDATION_ERROR_Configuration : EntityTypeConfiguration<EMS_BROKER_VALIDATION_ERROR>
    {
        public EMS_BROKER_VALIDATION_ERROR_Configuration()
        {
            
               Property(e => e.VALIDATIONID)
               .HasPrecision(38, 0);

            
                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERINTERFACEID)
                .IsUnicode(false);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXPORTTYPE)
                .IsUnicode(false);

            
                Property(e => e.EXPORTKEY)
                .IsUnicode(false);

            
                Property(e => e.ERRORTEXT)
                .IsUnicode(false);

            
                Property(e => e.CONNECTORFILEID)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSFERQUEUEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SEVERITY)
                .IsUnicode(false);


                Property(e => e.FILERECNUM)
                .HasPrecision(38, 0);


                Property(e => e.FIELDNAME)
                .IsUnicode(false);

                Property(e => e.RECORDTYPE)
                .IsUnicode(false);
        }
    }
}
