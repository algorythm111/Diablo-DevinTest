using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_DOCUMENT_IMAGE_Configuration : EntityTypeConfiguration<EMS_DOCUMENT_IMAGE>
    {
        public EMS_DOCUMENT_IMAGE_Configuration()
        {
            Property(e => e.DOCUMENTIMAGEID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.IMAGETAG)
                .IsUnicode(false);

            Property(e => e.IMAGEDESCR)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
