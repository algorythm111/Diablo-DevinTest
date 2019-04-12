using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class EMS_TAXABLE_GAIN_RULE_Configuration : EntityTypeConfiguration<EMS_TAXABLE_GAIN_RULE>
    {
        public EMS_TAXABLE_GAIN_RULE_Configuration()
        {
            Property(e => e.RULEID)
                .HasPrecision(38, 0);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);
            
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
