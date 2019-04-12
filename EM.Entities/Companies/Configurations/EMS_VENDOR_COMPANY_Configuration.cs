using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_VENDOR_COMPANY_Configuration : EntityTypeConfiguration<EMS_VENDOR_COMPANY>
    {
        public EMS_VENDOR_COMPANY_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.VENDOR_SERVICE_ID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANY_VENDOR_TOKEN)
                .IsUnicode(false);

            Property(e => e.APIKEY)
                .IsUnicode(false);

            Property(e => e.STATUS)
                .IsUnicode(false);
        }
    }
}
