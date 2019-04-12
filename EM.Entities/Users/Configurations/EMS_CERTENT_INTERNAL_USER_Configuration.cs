using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class EMS_CERTENT_INTERNAL_USER_Configuration : EntityTypeConfiguration<EMS_CERTENT_INTERNAL_USER>
    {
        public EMS_CERTENT_INTERNAL_USER_Configuration()
        {
            Property(e => e.USERID)
                .HasPrecision(38, 0);
            Property(e => e.ALLOWADMINACCESS)
                .IsFixedLength()
                .IsUnicode(false);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
