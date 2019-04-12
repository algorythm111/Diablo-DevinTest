using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_AUTOEX_COMPANY_CONFIG_Configuration : EntityTypeConfiguration<EMS_AUTOEX_COMPANY_CONFIG>
    {
        public EMS_AUTOEX_COMPANY_CONFIG_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.FTPADDRESS)
                .IsUnicode(false);

            Property(e => e.FTPPASSWORD)
                .IsUnicode(false);

            Property(e => e.DEFAULTFILTERID)
                .HasPrecision(38, 0);

            Property(e => e.FTPUSERNAME)
                .IsUnicode(false);

            Property(e => e.FTPSFLAG)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
