using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class EMS_RECHARGE_ALLOC_RULE_Configuration : EntityTypeConfiguration<EMS_RECHARGE_ALLOC_RULE>
    {
        public EMS_RECHARGE_ALLOC_RULE_Configuration()
        {
            Property(e => e.ALLOCID)
                .HasPrecision(38, 0);

            Property(e => e.COUNTRYCODE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.SPNAME)
                .IsUnicode(false);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
