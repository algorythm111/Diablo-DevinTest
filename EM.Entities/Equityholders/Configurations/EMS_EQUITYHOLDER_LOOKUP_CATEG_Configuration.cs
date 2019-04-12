using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_EQUITYHOLDER_LOOKUP_CATEG_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER_LOOKUP_CATEG>
    {
        public EMS_EQUITYHOLDER_LOOKUP_CATEG_Configuration()
        {
            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.LOOKUPCATEGORYID)
                .HasPrecision(38, 0);

            
                Property(e => e.LOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.FLAG_PARTSRECORD)
                .IsFixedLength()
                .IsUnicode(false);

        }
    }
}
