using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PLAN_RESERVE_FACTOR_Configuration : EntityTypeConfiguration<EMS_PLAN_RESERVE_FACTOR>
    {
        public EMS_PLAN_RESERVE_FACTOR_Configuration()
        {
            
        Property(e => e.PLANRESERVEFACTORID)
        .HasPrecision(38, 0);

            
                Property(e => e.EMSAWARDTYPEID)
                .HasPrecision(38, 0);

            
                Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.RESERVEFACTOR)
                .HasPrecision(38, 0);

            
                Property(e => e.ROUNDINGCHOICE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.APPLYMAXPERFORMANCEFACTOR)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.RETURNPERFCANCELLEDSHARES)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.DONOTDRAWSHARESFROMRESERVEPOOL)
               .IsFixedLength()
               .IsUnicode(false);

                Property(e => e.RETURNSHARESONMEASUREMENTDATE)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
