using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_ENROLLMENT_PERIOD_Configuration : EntityTypeConfiguration<ESPP_ENROLLMENT_PERIOD>
    {
        public ESPP_ENROLLMENT_PERIOD_Configuration()
        {
            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.ENROLLMENTPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.OFFERINGPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.ENROLLMENTNUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASEPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTH_HIREDATE)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTH_BIRTHDATE)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTH_LASTNAME)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTH_PARTICIPANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTH_TAXID)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTHDATE1)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTHDATE1DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.AUTHDATE2)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTHDATE2DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.USERDEFINED1)
                .HasPrecision(38, 0);

            
                Property(e => e.USERDEFINED1DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.USERDEFINED2)
                .HasPrecision(38, 0);

            
                Property(e => e.USERDEFINED2DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.USERDEFINED3)
                .HasPrecision(38, 0);

            
                Property(e => e.USERDEFINED3DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.USERDEFINED4)
                .HasPrecision(38, 0);

            
                Property(e => e.USERDEFINED4DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.LASTDAYTIME)
                .IsUnicode(false);
        }
    }
}
