using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_ENCRYPTIONKEYS_Configuration : EntityTypeConfiguration<EMS_COMPANY_ENCRYPTIONKEYS>
    {
        public EMS_COMPANY_ENCRYPTIONKEYS_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.KEYNAME)
                .IsUnicode(false);

            Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
