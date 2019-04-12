using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class EMS_RECHARGE_COUNTRY_RULE_Configuration : EntityTypeConfiguration<EMS_RECHARGE_COUNTRY_RULE>
    {
        public EMS_RECHARGE_COUNTRY_RULE_Configuration()
        {
            Property(e => e.ALLOCID)
                .HasPrecision(38, 0);

            Property(e => e.RULEID)
                .HasPrecision(38, 0);

            Property(e => e.PRICEDATEBASIS)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

        }
    }
}
