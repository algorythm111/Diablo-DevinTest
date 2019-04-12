using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Management.Configurations
{
    public class EASIMGT_SALESREP_PROD_COMRATE_Configuration : EntityTypeConfiguration<EASIMGT_SALESREP_PROD_COMRATE>
    {
        public EASIMGT_SALESREP_PROD_COMRATE_Configuration()
        {
            Property(e => e.SALESREPPRODCOMRATEID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYSALESREPID)
                .HasPrecision(38, 0);

            Property(e => e.PRODUCTITEMID)
                .HasPrecision(38, 0);

            Property(e => e.COMMISSIONRATE)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
