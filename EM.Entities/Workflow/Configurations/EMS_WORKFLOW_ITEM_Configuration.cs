using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WORKFLOW_ITEM_Configuration : EntityTypeConfiguration<EMS_WORKFLOW_ITEM>
    {
        public EMS_WORKFLOW_ITEM_Configuration()
        {

            Property(e => e.WORKFLOWITEMID)
            .HasPrecision(38, 0);


            Property(e => e.COMPANYID)
            .HasPrecision(38, 0);


            Property(e => e.WORKFLOWTYPEID)
            .HasPrecision(38, 0);


            Property(e => e.ITEMCODEID)
            .HasPrecision(38, 0);


            Property(e => e.ITEMHANDLER)
            .IsUnicode(false);


            Property(e => e.DESCR)
            .IsUnicode(false);


            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);


            Property(e => e.SYSTEMMESSAGEHANDLER).IsUnicode(false);


            HasMany(e => e.EMS_WORKFLOW_STEP)
                .WithRequired(e => e.EMS_WORKFLOW_ITEM)
                .HasForeignKey(e => e.CHILDWORKFLOWITEMID);


            HasMany(e => e.EMS_WORKFLOW_STEP1)
            .WithRequired(e => e.EMS_WORKFLOW_ITEM1)
            .HasForeignKey(e => e.PARENTWORKFLOWITEMID);
        }
    }
}
