using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class EMS_BLACKOUT_PERIOD_Configuration : EntityTypeConfiguration<EMS_BLACKOUT_PERIOD>
    {
        public EMS_BLACKOUT_PERIOD_Configuration()
        {
            
                Property(e => e.BLACKOUTPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.BLACKOUTPERIODNAME)
                .IsUnicode(false);

            
                Property(e => e.ALLEQUITYHOLDERS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.NAMEDEXECUTIVES)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.OFFICERS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.INSIDERS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DIRECTORS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TENPERCENTSHAREHOLDERS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECTION16INSIDERS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.IGNORENONSECT16EXEMPS)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
