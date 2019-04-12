using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_ALLOWABLE_LOGIN_IP_ADDR_Configuration : EntityTypeConfiguration<EMS_ALLOWABLE_LOGIN_IP_ADDR>
    {
        public EMS_ALLOWABLE_LOGIN_IP_ADDR_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.ALLOWABLELOGINIPADDRESS)
                .IsUnicode(false);
        }
    }
}
