using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_ISO_DD_Configuration : EntityTypeConfiguration<EMS_ISO_DD>
    {
        public EMS_ISO_DD_Configuration()
        {
            
                Property(e => e.ISODDID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXERCISEID)
                .HasPrecision(38, 0);

            
                Property(e => e.MARKETPRICEONDDDATE)
                .HasPrecision(38, 0);

            
                Property(e => e.NUMBEROFSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXABLEGAIN)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.CLIENTSEQUENCENO)
                .IsUnicode(false);

            
                Property(e => e.DISPOSITIONNUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.CLIENTDISPOSITIONNUM)
                .IsUnicode(false);

            
                Property(e => e.SOURCE)
                .IsUnicode(false);

            
                Property(e => e.FMVATEXERCISEDATE)
                .HasPrecision(38, 0);
        }
    }
}
