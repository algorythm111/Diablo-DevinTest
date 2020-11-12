using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Analytics
{
    public class EMS_OUTCOME_SCENARIO_LINK_Configuration : EntityTypeConfiguration<EMS_OUTCOME_SCENARIO_LINK>
    {
        public EMS_OUTCOME_SCENARIO_LINK_Configuration()
        {
            Property(e => e.SCENARIOID)
                .IsRequired()
                .HasPrecision(38, 0);

            Property(e => e.PROPOSEDSECURITYID)
                .IsOptional()
                .HasPrecision(38, 0);

            HasRequired(x => x.EMS_OUTCOME_SCENARIO)
                .WithMany(x => x.EMS_OUTCOME_SCENARIO_LINKS)
                .HasForeignKey(x => x.SCENARIOID)
                .WillCascadeOnDelete();

            //Property(e => e.PROPOSEDPLANID)
            //    .IsOptional()
            //    .HasPrecision(38, 0);

            // TODO !!! change to proposed !!!
            // HasOptional(x => x.EMS_PROPOSED_SECURITY) 
            HasOptional(x => x.BS__EMS_SECURITIES) 
                .WithMany()
                .HasForeignKey(c => c.PROPOSEDSECURITYID)
                .WillCascadeOnDelete();

            // TODO !!! change to proposed !!!
            //HasOptional(x => x.EMS_PROPOSED_STOCK_OPTION_PLAN)
            //HasOptional(x => x.BS__EMS_STOCK_OPTION_PLAN)
            //    .WithMany()
            //    .HasForeignKey(c => c.PROPOSEDPLANID)
            //    .WillCascadeOnDelete();
        }
    }
}
