using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_CLONED_Configuration : EntityTypeConfiguration<EMS_COMPANY_CLONED>
    {
        public EMS_COMPANY_CLONED_Configuration()
        {
            
                Property(e => e.COMPANYID_PREV)
                .HasPrecision(38, 0);

            
                Property(e => e.CLIENTCOMPANYID_PREV)
                .IsUnicode(false);

            
                Property(e => e.COMPANYID_NEW)
                .HasPrecision(38, 0);

            
                Property(e => e.BLACKOUT_INDICATOR)
                .IsUnicode(false);

            
                Property(e => e.JOBREQUESTER)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODSYSCONTEXT)
                .IsUnicode(false);

            
                Property(e => e.NEWDATALOADED)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
