using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Taxes.Configurations
{
    public class EMS_TAX_ITEM_WITHHOLDING_Configuration : EntityTypeConfiguration<EMS_TAX_ITEM_WITHHOLDING>
    {
        public EMS_TAX_ITEM_WITHHOLDING_Configuration()
        {
            Property(e => e.TAXITEMID)
                .HasPrecision(38, 0);

            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.TAXYEAR)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.AMOUNT)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
