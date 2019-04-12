using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class BS__EMS_VESTING_SCHEDULE_Configuration: EntityTypeConfiguration<BS__EMS_VESTING_SCHEDULE>
    {
        public BS__EMS_VESTING_SCHEDULE_Configuration()
        {
            
                Property(e => e.VESTINGSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.VESTINGYEARS)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                HasMany(e => e.BS__EMS_VESTING_SCHED_SEGMENT)
                .WithOptional(e => e.BS__EMS_VESTING_SCHEDULE)
                .HasForeignKey(e => new { e.VESTINGSCHEDULEID, e.ASOFDATE })
                .WillCascadeOnDelete();

        }
    }
}
