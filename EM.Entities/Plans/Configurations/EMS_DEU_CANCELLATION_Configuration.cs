using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_DEU_CANCELLATION_Configuration : EntityTypeConfiguration<EMS_DEU_CANCELLATION>
    {
        public EMS_DEU_CANCELLATION_Configuration()
        {
            Property(e => e.DEUCANCELLATIONID)
                .HasPrecision(38, 0);

            Property(e => e.SHARESCANCELLED)
                .HasPrecision(38, 0);

            Property(e => e.CASHDEUCANCELLED)
                .HasPrecision(38, 0);

            Property(e => e.DEUINTERESTCANCELLED)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.DIVEQUIVALENTSID)
                .HasPrecision(38, 0);

            Property(e => e.CANCELLATIONREASON)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.RSCANCELLATIONID)
                .HasPrecision(38, 0);
        }
    }
}
