using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.TokenStore.Configurations
{
    public class TOKEN_STORE_Configuration : EntityTypeConfiguration<TOKEN_STORE>
    {
        public TOKEN_STORE_Configuration()
        {
            Property(e => e.TOKENSTOREID)
                .HasPrecision(38, 0);
            Property(e => e.TOKENVALIDITYID)
                .HasPrecision(38, 0);
            Property(e => e.TOKENVALUE)
                 .IsUnicode(false);
            Property(e => e.MAXATTEMPTS)
                .HasPrecision(38, 0);
            Property(e => e.ATTEMPTS)
                .HasPrecision(38, 0);
        }
    }
}
