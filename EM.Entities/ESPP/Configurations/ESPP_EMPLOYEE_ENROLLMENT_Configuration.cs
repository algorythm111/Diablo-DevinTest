using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_EMPLOYEE_ENROLLMENT_Configuration : EntityTypeConfiguration<ESPP_EMPLOYEE_ENROLLMENT>
    {
        public ESPP_EMPLOYEE_ENROLLMENT_Configuration()
        {
            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.OFFERINGPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.ENROLLMENTSTATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SHAREPURCHASELIMIT)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ENROLLMENTTYPE)
                .IsUnicode(false);

            
                Property(e => e.PURCHASEPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.SYSENTRYSOURCE)
                .IsUnicode(false);

            
                Property(e => e.ROLLFWDTOOP)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLLFWDFROMOP)
                .HasPrecision(38, 0);

            
                Property(e => e.FMVATGRANT)
                .HasPrecision(38, 0);

            
                Property(e => e.ENROLLMENTID)
                .HasPrecision(38, 0);

            
                Property(e => e.OVERLIMITREFUND)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FRACTIONREFUND)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ONLYDDREPORT)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ENROLLMENTPERIODID)
                .HasPrecision(38, 0);
        }
    }
}
