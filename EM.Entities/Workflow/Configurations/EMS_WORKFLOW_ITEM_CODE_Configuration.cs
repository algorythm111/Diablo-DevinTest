using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WORKFLOW_ITEM_CODE_Configuration : EntityTypeConfiguration<EMS_WORKFLOW_ITEM_CODE>
    {
        public EMS_WORKFLOW_ITEM_CODE_Configuration()
        {
            Property(e => e.ITEMCODEID)
                .HasPrecision(38, 0);

            Property(e => e.ITEMCODE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.ITEMCODETYPEID)
                .HasPrecision(38, 0);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_WORKFLOW_NOTIFICATION)
                .WithOptional(e => e.EMS_WORKFLOW_ITEM_CODE)
                .WillCascadeOnDelete();
        }
    }
}
