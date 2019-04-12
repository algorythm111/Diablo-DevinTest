using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_AUTOEX_COMPANY_FILTER_Configuration : EntityTypeConfiguration<EMS_AUTOEX_COMPANY_FILTER>
    {
        public EMS_AUTOEX_COMPANY_FILTER_Configuration()
        {
            
                Property(e => e.AUTOEXFILTERID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.FILTERNAME)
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

            
                HasMany(e => e.EMS_AUTOEX_COMPANY_CONFIG)
                .WithOptional(e => e.EMS_AUTOEX_COMPANY_FILTER)
                .HasForeignKey(e => e.DEFAULTFILTERID);
        }
    }
}
