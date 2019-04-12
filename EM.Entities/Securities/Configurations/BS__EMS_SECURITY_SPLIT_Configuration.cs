using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class BS__EMS_SECURITY_SPLIT_Configuration : EntityTypeConfiguration<BS__EMS_SECURITY_SPLIT>
    {
        public BS__EMS_SECURITY_SPLIT_Configuration()
        {
            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.CONVERSIONFACTOR)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.NUMERATOR)
                .HasPrecision(38, 0);

            
                Property(e => e.DENOMINATOR)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVIDENDSPLIT)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.POSTSPLITSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.PRESPLITSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.SHAREROUNDING)
                .IsUnicode(false);

            
                Property(e => e.PRICEROUNDING)
                .IsUnicode(false);

            
                Property(e => e.PRICEROUNDINGPRECISION)
                .HasPrecision(38, 0);

            
                Property(e => e.PROCESSED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CLIENTSIGNOFF)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PRESERVEINTRINSICVALUE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PRESERVEFAIRVALUE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SOAAPPROVALUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYSPLITID)
                .HasPrecision(38, 0);

            
                Property(e => e.LEGACYSPLITFLAG)
                .HasPrecision(38, 0);

            
                Property(e => e.JOBID)
                .HasPrecision(38, 0);

            
                Property(e => e.JOBSTATUS)
                .IsUnicode(false);
        }
    }
}
