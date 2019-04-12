using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Management.Configurations
{
    public class EASIMGT_COMPANY_PRODUCT_Configuration : EntityTypeConfiguration<EASIMGT_COMPANY_PRODUCT>
    {
        public EASIMGT_COMPANY_PRODUCT_Configuration()
        {
            Property(e => e.COMPANYPRODUCTID)
                   .HasPrecision(38, 0);

            Property(e => e.PRODUCTITEMID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
