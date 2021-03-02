using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.LongShares.Configurations
{
    public class EMS_LONG_SHARES_RS_SALE_INT_BATCH_Configuration : EntityTypeConfiguration<EMS_LONG_SHARES_RS_SALE_INT_BATCH>
    {
        public EMS_LONG_SHARES_RS_SALE_INT_BATCH_Configuration()
        {
            ToTable("EMS_LONG_SHARES_RS_SALE_INT_BATCH");
            HasKey(x => x.ID);
            Property(x=>x.COMPANYID);
            Property(x=>x.LOTID);
            Property(x => x.CREATEDATE).IsRequired();
            HasRequired(x => x.BS__EMS_COMPANY).WithMany().HasForeignKey(x => x.COMPANYID);
            HasRequired(x => x.EMS_LONG_SHARES_LOT).WithMany().HasForeignKey(x => x.LOTID);
        }
    }
}
