using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_OPT_TERM_RVS_Configuration : EntityTypeConfiguration<EMS_OPT_TERM_RVS>
    {
        public EMS_OPT_TERM_RVS_Configuration()
        {
            HasIndex(e => e.GRANTID)
                .HasName("IDX_OPT_TERM_RVS_GRANTID");

            HasIndex(e => e.TERMINATIONTYPELOOKUPID)
                .HasName("IDX_OPT_TERM_RVS_TERMTYPE");

            HasIndex(e => e.TERMINATIONDATE)
                .HasName("IDX_OPT_TERM_RVS_TERMDATE");

            HasIndex(e => e.FLIPTERMTYPELOOKUPID)
                .HasName("IDX_OPT_TERM_RVS_FLIPTERMTYPELOOKUPID");

            HasIndex(e => new { e.GRANTID, e.TERMINATIONDATE, e.TERMINATIONTYPELOOKUPID })
                .IsUnique()
                .HasName("UQ_OPT_TERM_RVS");
        }
    }
}
