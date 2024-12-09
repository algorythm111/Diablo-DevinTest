using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_GRANT_TRANSFER_Configuration : EntityTypeConfiguration<EMS_GRANT_TRANSFER>
    {
        public EMS_GRANT_TRANSFER_Configuration()
        {
            Property(e => e.TRANSFERID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity).IsRequired();


            Property(e => e.SHARESTRANSFERRED)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            // Configure relationships for PARENT_OPTION_GRANT, CHILD_OPTION_GRANT, PARENT_AWARD_GRANT, CHILD_AWARD_GRANT
            HasOptional(e => e.PARENT_OPTION_GRANT)
                .WithMany()
                .HasForeignKey(e => e.PARENTOPTIONID)
                .WillCascadeOnDelete(false);

            HasOptional(e => e.CHILD_OPTION_GRANT)
                .WithMany()
                .HasForeignKey(e => e.OPTIONID)
                .WillCascadeOnDelete(false);

            HasOptional(e => e.PARENT_AWARD_GRANT)
                .WithMany()
                .HasForeignKey(e => e.PARENTAWARDID)
                .WillCascadeOnDelete(false);

            HasOptional(e => e.CHILD_AWARD_GRANT)
                .WithMany()
                .HasForeignKey(e => e.AWARDID)
                .WillCascadeOnDelete(false);
        }
    }
}
