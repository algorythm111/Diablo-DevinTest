using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Management.Configurations
{
    public class EASIMGT_COMPANY_SALESREP_Configuration : EntityTypeConfiguration<EASIMGT_COMPANY_SALESREP>
    {
        public EASIMGT_COMPANY_SALESREP_Configuration()
        {
            Property(e => e.COMPANYSALESREPID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYSALESREPNAME)
                .IsUnicode(false);
        }
    }
}
