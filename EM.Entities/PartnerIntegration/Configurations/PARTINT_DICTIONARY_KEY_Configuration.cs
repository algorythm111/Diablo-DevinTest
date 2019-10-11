using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.PartnerIntegration.Configurations
{
    public class PARTINT_DICTIONARY_KEY_Configuration : EntityTypeConfiguration<PARTINT_DICTIONARY_KEY>
    {
        public PARTINT_DICTIONARY_KEY_Configuration()
        {
            Property(e => e.PARTINTDICTIONARYKEYID)
                .HasPrecision(38, 0);

            Property(e => e.PARTNERID)
                .HasPrecision(38, 0);

            Property(e => e.NAME)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);
        }
    }
}
