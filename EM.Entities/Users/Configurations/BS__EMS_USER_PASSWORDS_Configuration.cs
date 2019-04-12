using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class BS__EMS_USER_PASSWORDS_Configuration : EntityTypeConfiguration<BS__EMS_USER_PASSWORDS>
    {
        public BS__EMS_USER_PASSWORDS_Configuration()
        {
            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
