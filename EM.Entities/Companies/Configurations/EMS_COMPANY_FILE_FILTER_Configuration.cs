using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_FILE_FILTER_Configuration : EntityTypeConfiguration<EMS_COMPANY_FILE_FILTER>
    {
        public EMS_COMPANY_FILE_FILTER_Configuration()
        {
            
               Property(e => e.COMPANYFILEFILTERID)
               .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.FILTERNAME)
                .IsUnicode(false);

            
                Property(e => e.FILTERTYPE)
                .IsUnicode(false);

            
                Property(e => e.FILTERCATEGORY)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ACTIVEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.BRANCHES)
                .IsUnicode(false);

            
                Property(e => e.COMPENSATIONSOURCES)
                .IsUnicode(false);

            
                Property(e => e.DEPARTMENTS)
                .IsUnicode(false);

            
                Property(e => e.SECTIONS)
                .IsUnicode(false);

            
                Property(e => e.SECURITYHOLDERCATEGORIES)
                .IsUnicode(false);

            
                Property(e => e.SUBSIDIARIES)
                .IsUnicode(false);

            
                Property(e => e.PLANS)
                .IsUnicode(false);

            
                Property(e => e.AWARDTYPES)
                .IsUnicode(false);
        }
    }
}
