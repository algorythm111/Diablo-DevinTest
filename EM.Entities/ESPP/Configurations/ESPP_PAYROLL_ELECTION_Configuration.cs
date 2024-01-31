using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_PAYROLL_ELECTION_Configuration : EntityTypeConfiguration<ESPP_PAYROLL_ELECTION>
    {
        public ESPP_PAYROLL_ELECTION_Configuration()
        {
            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ESPPPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.PERCENTORDOLLAR)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ELECTIONAMT)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.SYSENTRYSOURCE)
                .IsUnicode(false);

            
                Property(e => e.REFUNDTXNID)
                .HasPrecision(38, 0);

            
                Property(e => e.SUSPEND)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.MODIFICATION)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.REFUND)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ENROLLMENTID)
                .HasPrecision(38, 0);

            
                Property(e => e.WITHDRAW)
                .IsFixedLength()
                .IsUnicode(false);
                
                Property(e => e.PAYROLLELECTIONID)
                    .HasPrecision(38, 0);

                Property(e => e.ENROLLMENTCURRENCY)
                    .HasMaxLength(3)
                    .IsFixedLength()
                    .IsUnicode(false);
        }
    }
}
