using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_DEL_SUPPLEMENTAL_OVERRIDES_Configuration : EntityTypeConfiguration<EMS_DEL_SUPPLEMENTAL_OVERRIDES>
    {
        public EMS_DEL_SUPPLEMENTAL_OVERRIDES_Configuration()
        {
            
               Property(e => e.DELSUPPOVRSCHID)
               .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.SUPPOVRTABLECODE)
                .IsUnicode(false);

            
                Property(e => e.JOBREQUESTER)
                .IsUnicode(false);

            
                Property(e => e.POSTEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODSYSCONTEXT)
                .IsUnicode(false);
        }
    }
}
