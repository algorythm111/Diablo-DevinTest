using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WEB_SITE_OBJECT_Configuration : EntityTypeConfiguration<EMS_WEB_SITE_OBJECT>
    {
        public EMS_WEB_SITE_OBJECT_Configuration()
        {
            Property(e => e.OBJECTID)
                .HasPrecision(38, 0);


            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);


            Property(e => e.OBJECTGROUP)
                .IsUnicode(false);


            Property(e => e.OBJECTTYPE)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.OBJECTKEY)
                .IsUnicode(false);


            Property(e => e.OBJECTVALUE)
                .IsUnicode(false);

        }
    }
}