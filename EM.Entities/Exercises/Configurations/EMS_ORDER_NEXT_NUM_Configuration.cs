using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Exercises.Configurations
{
    public class EMS_ORDER_NEXT_NUM_Configuration : EntityTypeConfiguration<EMS_ORDER_NEXT_NUM>
    {
        public EMS_ORDER_NEXT_NUM_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);
            Property(e => e.NEXTNUMBER)
                .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
