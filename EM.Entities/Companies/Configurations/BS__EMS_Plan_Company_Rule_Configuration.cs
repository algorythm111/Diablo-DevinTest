using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class BS__EMS_Plan_Company_Rule_Configuration : EntityTypeConfiguration<BS__EMS_PLAN_COMPANY_RULE>
    {
        public BS__EMS_Plan_Company_Rule_Configuration()
        {
            Property(e => e.RULEUID)
                .IsRequired();

            Property(e => e.STOCKOPTIONPLANID)
                .IsRequired();

            Property(e => e.PRIORITYOFRULE)
                .IsRequired();

            Property(e => e.ISDELETED)
                .IsRequired()
                .HasMaxLength(1);

            Property(e => e.CREATIONDATE)
                .IsRequired();

            Property(e => e.CREATEDBYUSERID)
                .IsRequired();

            Property(e => e.LASTMODUSERID)
                .IsRequired();

            Property(e => e.LASTMODDATETIME)
                .IsRequired();

            HasKey(e => new { e.STOCKOPTIONPLANID, e.RULEUID });

            HasRequired(e => e.BS__EMS_Company_Rule)
                .WithMany()
                .HasForeignKey(e => e.RULEUID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_STOCK_OPTION_PLAN)
                .WithMany()
                .HasForeignKey(e => e.STOCKOPTIONPLANID)
                .WillCascadeOnDelete(true);
        }
    }
}
