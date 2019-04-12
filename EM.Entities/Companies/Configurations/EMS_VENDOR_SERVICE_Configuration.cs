using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_VENDOR_SERVICE_Configuration : EntityTypeConfiguration<EMS_VENDOR_SERVICE>
    {
        public EMS_VENDOR_SERVICE_Configuration()
        {
            
               Property(e => e.ID)
               .HasPrecision(38, 0);

            
                Property(e => e.SERVICENAME)
                .IsUnicode(false);

            
                Property(e => e.SERVICEDESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.SERVICEENDPOINTURL)
                .IsUnicode(false);

            
                Property(e => e.SERVICEAPIKEY)
                .IsUnicode(false);

            
                Property(e => e.STATUS)
                .IsUnicode(false);

            
                Property(e => e.VERSION)
                .IsUnicode(false);

            
                Property(e => e.SERVICETYPE)
                .IsUnicode(false);

            
                HasMany(e => e.EMS_VENDOR_COMPANY)
                .WithRequired(e => e.EMS_VENDOR_SERVICE)
                .HasForeignKey(e => e.VENDOR_SERVICE_ID);
        }
    }
}
