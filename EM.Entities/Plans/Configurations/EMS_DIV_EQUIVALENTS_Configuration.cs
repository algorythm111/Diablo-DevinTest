using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_DIV_EQUIVALENTS_Configuration : EntityTypeConfiguration<EMS_DIV_EQUIVALENTS>
    {
        public EMS_DIV_EQUIVALENTS_Configuration()
        {
            
                Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVEQUIVALENTSID)
                .HasPrecision(38, 0);

            
                Property(e => e.FMV)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVIDEND)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.CALCULATIONUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVEQUIVPAYMENTID)
                .HasPrecision(38, 0);

            
                Property(e => e.UNVESTEDUNITS)
                .HasPrecision(38, 0);

            
                Property(e => e.DECANCELLED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DESEQUENCENUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.NRSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.VESTINGSCHEDULEID)
                .HasPrecision(38, 0);

                Property(e => e.RESIDUALAMOUNT)
                .HasPrecision(38, 0);

                Property(e => e.PREVIOUSRESIDUALAMOUNT)
               .HasPrecision(38, 0);

                Property(e => e.RESIDUALSHARE)
                .HasPrecision(38, 0);

                Property(e => e.RESIDUALADJUSTEDDIVEQSID)
                .HasPrecision(38, 0);

                Property(e => e.ISINPREVIEW)
                    .IsFixedLength()
                    .IsUnicode(false);
        }
    }
}
