using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RS_TERM_RVS_Configuration : EntityTypeConfiguration<EMS_RS_TERM_RVS>
    {
        public EMS_RS_TERM_RVS_Configuration()
        {
            HasIndex(e => e.RSAWARDID)
                .HasName("IDX_RS_TERM_RVS_AWARDID");

            HasIndex(e => e.TERMINATIONTYPELOOKUPID)
                .HasName("IDX_RS_TERM_RVS_TERMTYPE");

            HasIndex(e => e.TERMINATIONDATE)
                .HasName("IDX_RS_TERM_RVS_TERMDATE");

            HasIndex(e => e.FLIPTERMTYPELOOKUPID)
                .HasName("IDX_RS_TERM_RVS_FLIPTERMTYPELOOKUPID");

            HasIndex(e => new { e.RSAWARDID, e.TERMINATIONDATE, e.TERMINATIONTYPELOOKUPID })
                .IsUnique()
                .HasName("UQ_RS_TERM_RVS");
        }
    }
}
