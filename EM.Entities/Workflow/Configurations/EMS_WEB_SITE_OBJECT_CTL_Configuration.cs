using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WEB_SITE_OBJECT_CTL_Configuration : EntityTypeConfiguration<EMS_WEB_SITE_OBJECT_CTL>
    {
        public EMS_WEB_SITE_OBJECT_CTL_Configuration()
        {
            Property(e => e.OBJECTID)
                .HasPrecision(38, 0);

            Property(e => e.CONTROLTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ISREQUIRED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.DEFAULTVALUE)
                .IsUnicode(false);

            Property(e => e.CONTROLVALUES)
                .IsUnicode(false);

            Property(e => e.ORIENTATION)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.CONTROLROWS)
                .HasPrecision(38, 0);

            Property(e => e.CONTROLCOLS)
                .HasPrecision(38, 0);

            Property(e => e.CONTROLWIDTH)
                .HasPrecision(38, 0);

            Property(e => e.TEXTTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ISCHECKED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ISMULTISELECT)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.CONTROLTRIGGER)
                .IsUnicode(false);


        }

    }
}