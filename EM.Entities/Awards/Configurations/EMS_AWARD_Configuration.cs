using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_AWARD_Configuration : EntityTypeConfiguration<EMS_AWARD>
    {
        public EMS_AWARD_Configuration()
        {
            
                Property(e => e.EMSAWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.EMSAWARDTYPEID)
                .HasPrecision(38, 0);

            
                Property(e => e.EMSPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESAWARDED)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);


            HasMany(e => e.EMS_TRANSACTION)
            .WithOptional(e => e.EMS_AWARD)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_VESTING_SCHEDULE)
            .WithOptional(e => e.EMS_AWARD)
            .WillCascadeOnDelete();
        }
    }
}
