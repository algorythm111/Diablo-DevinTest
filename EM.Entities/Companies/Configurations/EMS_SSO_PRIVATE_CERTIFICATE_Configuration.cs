using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_SSO_PRIVATE_CERTIFICATE_Configuration : EntityTypeConfiguration<EMS_SSO_PRIVATE_CERTIFICATE>
    {
        public EMS_SSO_PRIVATE_CERTIFICATE_Configuration()
        {
            Property(e => e.PRIVATECERTID)
                .HasPrecision(38, 0);

            Property(e => e.CERTIFICATETYPE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_SSO_PROVIDER)
                .WithOptional(e => e.EMS_SSO_PRIVATE_CERTIFICATE)
                .WillCascadeOnDelete();
        }
    }
}
