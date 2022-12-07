using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_CONTACT_Configuration : EntityTypeConfiguration<EMS_COMPANY_CONTACT>
    {
        public EMS_COMPANY_CONTACT_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.CONTACTTYPEID)
                .HasPrecision(38, 0);

            Property(e => e.CONTACTINFOID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
