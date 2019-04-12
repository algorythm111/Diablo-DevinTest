using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class BS__EMS_USER_ROLE_Configuration : EntityTypeConfiguration<BS__EMS_USER_ROLE>
    {
        public BS__EMS_USER_ROLE_Configuration()
        {
            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            HasMany(e => e.BS__EMS_USER_SECURITY_LEVEL)
                .WithRequired(e => e.BS__EMS_USER_ROLE)
                .HasForeignKey(e => new { e.ROLEID, e.USERID });


        }
    }
}
