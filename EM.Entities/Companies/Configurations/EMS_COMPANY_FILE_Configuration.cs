using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_FILE_Configuration : EntityTypeConfiguration<EMS_COMPANY_FILE>
    {
        public EMS_COMPANY_FILE_Configuration()
        {
            
                Property(e => e.FILEID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.TYPEID)
                .HasPrecision(38, 0);

            
                Property(e => e.DESCR)
                .IsUnicode(false);

            
                Property(e => e.FILENAME)
                .IsUnicode(false);

            
                Property(e => e.CONTENTTYPE)
                .IsUnicode(false);

            
                Property(e => e.FILESIZE)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                HasOptional(e => e.EMS_COMPANY_FILE_DATA)
                .WithRequired(e => e.EMS_COMPANY_FILE)
                .WillCascadeOnDelete();
        }
    }
}
