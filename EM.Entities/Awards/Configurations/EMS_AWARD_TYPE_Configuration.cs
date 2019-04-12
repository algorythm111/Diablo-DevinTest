using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_AWARD_TYPE_Configuration : EntityTypeConfiguration<EMS_AWARD_TYPE>
    {
        public EMS_AWARD_TYPE_Configuration()
        {
            Property(e => e.EMSAWARDTYPEID)
                .HasPrecision(38, 0);

            Property(e => e.EMSAWARDTYPECODE)
                .IsUnicode(false);

            Property(e => e.EMSAWARDTYPEDESCRIPTION)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.SECONDARYCODE)
                .IsUnicode(false);

            Property(e => e.AWARDGROUPTYPECODE)
                .IsFixedLength()
                .IsUnicode(false);

            HasMany(e => e.EMS_AWARD)
                .WithOptional(e => e.EMS_AWARD_TYPE)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_PLAN_RESERVE_FACTOR)
                .WithOptional(e => e.EMS_AWARD_TYPE)
                .WillCascadeOnDelete();
        }
    }
}
