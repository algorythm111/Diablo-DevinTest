using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Menus.Configurations
{
    public class BS__EMS_MENU_ITEM_Configuration : EntityTypeConfiguration<BS__EMS_MENU_ITEM>
    {
        public BS__EMS_MENU_ITEM_Configuration()
        {
            Property(e => e.MENUID)
                .HasPrecision(38, 0);

            Property(e => e.CAPTION)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            Property(e => e.URL)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
