using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_LTEIP_AWARD_Configuration : EntityTypeConfiguration<EMS_LTEIP_AWARD>
    {
        public EMS_LTEIP_AWARD_Configuration()
        {
            Property(e => e.LTEIPAWARDID)
                .HasPrecision(38, 0);


            Property(e => e.LTEIPPERFPERIODID)
                .HasPrecision(38, 0);

            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.PERCENTINSTOCK)
                .HasPrecision(38, 0);

            Property(e => e.CASHAWARD)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.STOCKPRICE)
                .HasPrecision(38, 0);

            Property(e => e.TOTALSTOCKTAKEN)
                .HasPrecision(38, 0);

            Property(e => e.TOTALCASHTAKEN)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_LTEIP_AWARD_PAYOUT)
                .WithOptional(e => e.EMS_LTEIP_AWARD)
                .WillCascadeOnDelete();
        }
    }
}
