using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class EMS_SSO_FEDERATIONID_MAP_Configuration : EntityTypeConfiguration<EMS_SSO_FEDERATIONID_MAP>
    {
        public EMS_SSO_FEDERATIONID_MAP_Configuration()
        {
            Property(e => e.SSOMAPID)
                .HasPrecision(38, 0);

            Property(e => e.FEDERATIONID)
                .IsUnicode(false);

            Property(e => e.PROVIDERID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.IDTYPE)
                .IsUnicode(false);

            Property(e => e.TABLENAME)
                .IsUnicode(false);

            Property(e => e.FIELDNAME)
                .IsUnicode(false);

            Property(e => e.FIELDVALUE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
