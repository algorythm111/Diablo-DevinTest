using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Menus.Configurations
{
    public class BS__EMS_MENU_ITEM_SECURITY_Configuration : EntityTypeConfiguration<BS__EMS_MENU_ITEM_SECURITY>
    {
        public BS__EMS_MENU_ITEM_SECURITY_Configuration()
        {
            Property(e => e.MENUID)
                .HasPrecision(38, 0);

            Property(e => e.SECURITYLEVEL)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            HasMany(e => e.BS__EMS_USER_SECURITY_LEVEL)
                .WithOptional(e => e.BS__EMS_MENU_ITEM_SECURITY)
                .HasForeignKey(e => new { e.MENUID, e.SECURITYLEVEL })
                .WillCascadeOnDelete();
        }
    }
}
