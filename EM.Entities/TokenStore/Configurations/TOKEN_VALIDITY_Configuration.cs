using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.TokenStore.Configurations
{
    public class TOKEN_VALIDITY_Configuration : EntityTypeConfiguration<TOKEN_VALIDITY>
    {
        public TOKEN_VALIDITY_Configuration()
        {
            Property(e => e.TOKENVALIDITYID)
                .HasPrecision(38, 0);
            Property(e => e.TOKENVALIDITYCODE)
                 .IsUnicode(false);
            Property(e => e.DESCRIPTION)
                 .IsUnicode(false);
            HasMany(e => e.TOKEN_STORE)
                .WithRequired(e => e.TOKEN_VALIDITY)
                .WillCascadeOnDelete(false);
        }
    }
}
