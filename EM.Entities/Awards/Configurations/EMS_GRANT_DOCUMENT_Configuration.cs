using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_GRANT_DOCUMENT_Configuration : EntityTypeConfiguration<EMS_GRANT_DOCUMENT>
    {
        public EMS_GRANT_DOCUMENT_Configuration()
        {
            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.CONTENTTYPE)
                .IsUnicode(false);

            
                Property(e => e.FILENAME)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.DOCID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTDOCID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXERCISEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SIGNPAD)
                .IsUnicode(false);
        }
    }
}
