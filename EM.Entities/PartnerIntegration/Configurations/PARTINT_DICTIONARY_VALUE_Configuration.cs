using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.PartnerIntegration.Configurations
{
    public class PARTINT_DICTIONARY_VALUE_Configuration : EntityTypeConfiguration<PARTINT_DICTIONARY_VALUE>
    {
        public PARTINT_DICTIONARY_VALUE_Configuration()
        {
            Property(e => e.PARTINTDICTIONARYKEYID)
                .HasPrecision(38, 0);

            Property(e => e.VALUE)
                .IsUnicode(false);
        }
    }
}
