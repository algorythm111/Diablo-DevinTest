using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RS_AWARD_BANKING_Configuration : EntityTypeConfiguration<EMS_RS_AWARD_BANKING>
    {
        public EMS_RS_AWARD_BANKING_Configuration()
        {
            
                Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.SEGMENTMETRICID)
                .HasPrecision(38, 0);

            
                Property(e => e.MINPERFFACTOR)
                .HasPrecision(38, 0);

            
                Property(e => e.MAXPERFFACTOR)
                .HasPrecision(38, 0);

            
                Property(e => e.ACTUALPERFFACTOR)
                .HasPrecision(38, 0);

            
                Property(e => e.CANCELLEDSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.INCREMENTALSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.TARGETSHARESFORMETRIC)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            Property(e => e.POSTPERFTARGETDEUSFORMETRIC)
               .HasPrecision(38, 0);

            Property(e => e.POSTPERFINCREMENTALDEUS)
               .HasPrecision(38, 0);

            Property(e => e.POSTPERFCANCELLEDDEUS)
               .HasPrecision(38, 0);

            Property(e => e.POSTPERFEVENTDEUSHARES)
               .HasPrecision(38, 0);
        }
    }
}
