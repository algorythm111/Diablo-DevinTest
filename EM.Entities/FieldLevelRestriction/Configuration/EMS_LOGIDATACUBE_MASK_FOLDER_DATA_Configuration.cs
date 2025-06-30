using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.FieldLevelRestriction.Configuration
{
    public class EMS_LOGIDATACUBE_MASK_FOLDER_DATA_Configuration : EntityTypeConfiguration<EMS_LOGIDATACUBE_MASK_FOLDER_DATA>
    {
        public EMS_LOGIDATACUBE_MASK_FOLDER_DATA_Configuration()
        {
            // Property mappings
            Property(e => e.Id)
                .HasColumnName("ID")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(e => e.MaskId)
                .HasColumnName("MASKID")
                .IsRequired();

            Property(e => e.DatacubeFolderId)
                .HasColumnName("DATACUBEFOLDERID")
                .IsRequired();

            Property(e => e.RestrictionValue)
               .HasColumnName("RESTRICTIONVALUE");

            Property(e => e.LastModUserId)
                .HasColumnName("LASTMODUSERID")
                .IsRequired();

            Property(e => e.LastModDatetime)
                .HasColumnName("LASTMODDATETIME")
                .IsRequired();
        }
    }
}
