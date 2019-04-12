using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WORKFLOW_ITEM_CODE_TYPE_Configuration : EntityTypeConfiguration<EMS_WORKFLOW_ITEM_CODE_TYPE>
    {
        public EMS_WORKFLOW_ITEM_CODE_TYPE_Configuration()
        {
            Property(e => e.ITEMCODETYPEID)
                .HasPrecision(38, 0);

            Property(e => e.ITEMCODETYPE)
                .IsUnicode(false);
        }
    }
}
