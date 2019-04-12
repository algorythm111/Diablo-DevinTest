using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Menus.Configurations
{
    public class BS__EMS_ROLE_MENU_ITEM_Configuration : EntityTypeConfiguration<BS__EMS_ROLE_MENU_ITEM>
    {
        public BS__EMS_ROLE_MENU_ITEM_Configuration()
        {
            
                Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.MENUID)
                .HasPrecision(38, 0);

            
                Property(e => e.UPPERROLEMENUID)
                .HasPrecision(38, 0);

            
                Property(e => e.SORTORDER)
                .HasPrecision(38, 0);

            
                Property(e => e.ITEMLEVEL)
                .HasPrecision(38, 0);

            
                Property(e => e.CHILDCOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.VISIBLEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.VISIBLEPRODUCTITEMID)
                .HasPrecision(38, 0);

            
                Property(e => e.VISIBLECOMPANYDATABASEFIELD)
                .IsUnicode(false);

            
                HasMany(e => e.BS__EMS_USER_SECURITY_LEVEL)
                .WithRequired(e => e.BS__EMS_ROLE_MENU_ITEM)
                .HasForeignKey(e => new { e.ROLEID, e.MENUID });
        }
    }
}
