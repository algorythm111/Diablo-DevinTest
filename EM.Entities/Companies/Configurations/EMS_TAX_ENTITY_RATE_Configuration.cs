using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_TAX_ENTITY_RATE_Configuration : EntityTypeConfiguration<EMS_TAX_ENTITY_RATE>
    {
        public EMS_TAX_ENTITY_RATE_Configuration()
        {
            Property(e => e.TAXENTITYID)
                .HasPrecision(38, 0);

            Property(e => e.EFFECTIVETAXRATE)
                .HasPrecision(38, 0);

            Property(e => e.TAXDEDUCTIONALLOWED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.NOLPOSITION)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.DEFAULTCORPRATEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
