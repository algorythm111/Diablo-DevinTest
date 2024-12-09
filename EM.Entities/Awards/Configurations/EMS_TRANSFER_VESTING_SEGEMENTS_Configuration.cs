using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_TRANSFER_VESTING_SEGEMENTS_Configuration : EntityTypeConfiguration<EMS_TRANSFER_VESTING_SEGEMENTS>
    {
        public EMS_TRANSFER_VESTING_SEGEMENTS_Configuration()
        {
            Property(e => e.TRANSVESTINGSEGID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity).IsRequired();

            Property(e => e.SHARESTRANSFERRED)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
