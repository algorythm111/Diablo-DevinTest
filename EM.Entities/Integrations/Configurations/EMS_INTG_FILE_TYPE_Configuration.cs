using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Integrations.Configurations
{
    public class EMS_INTG_FILE_TYPE_Configuration : EntityTypeConfiguration<EMS_INTG_FILE_TYPE>
    {
        public EMS_INTG_FILE_TYPE_Configuration()
        {
            Property(e => e.FILETYPEID)
                .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
            HasMany(e => e.EMS_INTG_DATASET_FILE)
                .WithRequired(e => e.EMS_INTG_FILE_TYPE)
                .WillCascadeOnDelete(false);
        }
    }
}
