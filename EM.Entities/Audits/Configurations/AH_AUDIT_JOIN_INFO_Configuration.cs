using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Audits.Configurations
{
    public class AH_AUDIT_JOIN_INFO_Configuration : EntityTypeConfiguration<AH_AUDIT_JOIN_INFO>
    {
        public AH_AUDIT_JOIN_INFO_Configuration()
        {
            Property(e => e.ID)
                .HasPrecision(38, 0);

            Property(e => e.NODEID)
                .HasPrecision(38, 0);

            Property(e => e.ALIAS)
                .IsUnicode(false);

            Property(e => e.TABLENAME)
                .IsUnicode(false);

            Property(e => e.AUDITTABLENAME)
                .IsUnicode(false);

            Property(e => e.DEFAULTSELECT)
                .IsUnicode(false);

            Property(e => e.JOINSTRING)
                .IsUnicode(false);
        }
    }
}
