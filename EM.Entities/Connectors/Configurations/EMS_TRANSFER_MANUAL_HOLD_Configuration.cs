using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_TRANSFER_MANUAL_HOLD_Configuration : EntityTypeConfiguration<EMS_TRANSFER_MANUAL_HOLD>
    {
        public EMS_TRANSFER_MANUAL_HOLD_Configuration()
        {
            // Property configurations
            Property(e => e.MANUALHOLDID)
                .IsRequired()
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity); 

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODBYUSERID)
                .HasPrecision(38, 0);           

            // Relationships
            HasRequired(e => e.BS__EMS_COMPANY)
                .WithMany()
                .HasForeignKey(e => e.COMPANYID)
                .WillCascadeOnDelete(true);

            HasOptional(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LASTMODBYUSERID)
                .WillCascadeOnDelete(false);
        }
    }
}
