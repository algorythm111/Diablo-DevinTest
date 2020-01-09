using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Audits.Configurations
{
    public class AH_AUDIT_TYPE_NODE_Configuration : EntityTypeConfiguration<AH_AUDIT_TYPE_NODE>
    {
        public AH_AUDIT_TYPE_NODE_Configuration()
        {
            Property(e => e.NODEID)
                .HasPrecision(38, 0);

            Property(e => e.TYPEID)
                .HasPrecision(38, 0);

            Property(e => e.PARENTNODEID)
                .HasPrecision(38, 0);

            Property(e => e.NAME)
                .IsUnicode(false);

            Property(e => e.TABLENAME)
                .IsUnicode(false);

            Property(e => e.AUDITTABLENAME)
                .IsUnicode(false);

            Property(e => e.FILTERS)
                .IsUnicode(false);

            Property(e => e.ISCOMPANYFILTER)
                .IsUnicode(false);

            Property(e => e.KEYS)
                .IsUnicode(false);

            Property(e => e.PARENTJOIN)
                .IsUnicode(false);

            HasMany(e => e.AH_AUDIT_JOIN_INFO_LIST)
                .WithRequired(e => e.AH_AUDIT_TYPE_NODE)
                .WillCascadeOnDelete();

            HasOptional(e=>e.PARENTNODE)
                .WithMany(e=>e.CHILDRENNODES)
                .HasForeignKey(e=>e.PARENTNODEID)
                .WillCascadeOnDelete(false);

        }
    }
}
