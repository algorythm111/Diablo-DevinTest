using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Termination.Configurations
{
    public class EMS_TERM_RULE_QLF_COND_ARG_Configuration : EntityTypeConfiguration<EMS_TERM_RULE_QLF_COND_ARG>
    {
        public EMS_TERM_RULE_QLF_COND_ARG_Configuration()
        {
            HasIndex(e => new { e.CONDITIONID, e.SORTORDER })
                .IsUnique()
                .HasName("UK_EMS_TERM_RULE_QLF_COND_ARG_ORDER");
        }
    }
}
