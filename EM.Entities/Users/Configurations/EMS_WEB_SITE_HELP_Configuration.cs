using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class EMS_WEB_SITE_HELP_Configuration : EntityTypeConfiguration<EMS_WEB_SITE_HELP>
    {
        public EMS_WEB_SITE_HELP_Configuration()
        {
            
               Property(e => e.HELPID)
               .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.HELPKEY)
                .IsUnicode(false);

            
                Property(e => e.HELPSUBKEY)
                .IsUnicode(false);

            
                Property(e => e.WIDTH)
                .HasPrecision(38, 0);

            
                Property(e => e.HEIGHT)
                .HasPrecision(38, 0);

            
                Property(e => e.CONTENTTYPE)
                .IsUnicode(false);

            
                Property(e => e.CHARDATA)
                .IsUnicode(false);
        }
    }
}
