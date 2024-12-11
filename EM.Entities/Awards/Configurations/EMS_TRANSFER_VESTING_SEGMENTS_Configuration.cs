using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_TRANSFER_VESTING_SEGMENTS_Configuration : EntityTypeConfiguration<EMS_TRANSFER_VESTING_SEGMENTS>
    {
        public EMS_TRANSFER_VESTING_SEGMENTS_Configuration()
        {
            Property(e => e.TRANSVESTINGSEGID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity).IsRequired();

            Property(e => e.SHARESTRANSFERRED)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
