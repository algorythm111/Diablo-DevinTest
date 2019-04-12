using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_PLAN_AWARD_TYPE_Configuration : EntityTypeConfiguration<EMS_PLAN_AWARD_TYPE>
    {
        public EMS_PLAN_AWARD_TYPE_Configuration()
        {
            Property(e => e.EMSPLANID)
                .HasPrecision(38, 0);

            Property(e => e.EMSAWARDTYPEID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.ACCELERATEVESTINGATRETIREMENT)
                .IsFixedLength()
                .IsUnicode(false);

        }
    }
}
