using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Menus.Configurations
{
    public class EMS_APP_DEPLOYMENT_Configuration : EntityTypeConfiguration<EMS_APP_DEPLOYMENT>
    {
        public EMS_APP_DEPLOYMENT_Configuration()
        {
            Property(e => e.KEYNAME)
                .IsUnicode(false);

            Property(e => e.KEYVALUE)
                .IsUnicode(false);

            Property(e => e.KEYDESCRIPTION)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.KEYDATA)
                .IsUnicode(false);
        }
    }
}
