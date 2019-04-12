using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RS_FAIR_VALUE_DETAILS_Configuration : EntityTypeConfiguration<EMS_RS_FAIR_VALUE_DETAILS>
    {
        public EMS_RS_FAIR_VALUE_DETAILS_Configuration()
        {
            Property(e => e.AWARDID)
                .HasPrecision(38, 0);

            Property(e => e.FAIRMARKETVALUE)
                .IsUnicode(false);

            Property(e => e.PURCHASEPRICE)
                .IsUnicode(false);

            Property(e => e.FAIRVALUE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.RSFVID)
                .HasPrecision(38, 0);
        }
    }
}
