using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Audits.Configurations
{
    public class AH_AUDIT_TYPE_Configuration : EntityTypeConfiguration<AH_AUDIT_TYPE>
    {
        public AH_AUDIT_TYPE_Configuration()
        {
            Property(e => e.TYPEID)
                .HasPrecision(38, 0);

            Property(e => e.TYPEORDER)
                .HasPrecision(38, 0);

            Property(e => e.TYPENAME)
                .IsUnicode(false);

            Property(e => e.ISVISIBLE)
                .IsUnicode(false);
        }
    }
}
