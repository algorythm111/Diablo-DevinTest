using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_SCHEDULE_Configuration : EntityTypeConfiguration<EMS_SCHEDULE>
    {
        public EMS_SCHEDULE_Configuration()
        {
            
                Property(e => e.SCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SCHEDULENAME)
                .IsUnicode(false);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.SCHEDULECODE)
                .IsUnicode(false);

            
                Property(e => e.SCHEDULESUBCODE)
                .IsUnicode(false);

            
                Property(e => e.REPEATVALUECODE)
                .IsUnicode(false);

            
                Property(e => e.YTDSUPPCOMPLOOKBACKDAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.DESCRIPTION)
                .IsUnicode(false);
        }
    }
}
