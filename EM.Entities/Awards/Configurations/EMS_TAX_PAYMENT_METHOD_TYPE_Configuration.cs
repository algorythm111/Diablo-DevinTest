using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_TAX_PAYMENT_METHOD_TYPE_Configuration : EntityTypeConfiguration<EMS_TAX_PAYMENT_METHOD_TYPE>
    {
        public EMS_TAX_PAYMENT_METHOD_TYPE_Configuration()
        {
            Property(e => e.TAXPAYMENTMETHODID)
                .HasPrecision(38, 0);

            Property(e => e.TAXPAYMENTMETHODDESCRIPTION)
                .IsUnicode(false);

            Property(e => e.TAXPAYMENTMETHOD)
                .IsUnicode(false);

        }
    }
}
