using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_AUTH_USER_Configuration : EntityTypeConfiguration<EMS_COMPANY_AUTH_USER>
    {
        public EMS_COMPANY_AUTH_USER_Configuration()
        {
            
                Property(e => e.USERAUTHID)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTHORIZATIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.FIRSTNAME)
                .IsUnicode(false);

            
                Property(e => e.LASTNAME)
                .IsUnicode(false);

            
                Property(e => e.EQUITYHOLDERCODE)
                .IsUnicode(false);

            
                Property(e => e.AUTH1VALUE)
                .IsUnicode(false);

            
                Property(e => e.AUTH2VALUE)
                .IsUnicode(false);

            
                Property(e => e.AUTH3VALUE)
                .IsUnicode(false);

            
                Property(e => e.AUTH4VALUE)
                .IsUnicode(false);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ELIGIBILITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.STATUSCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.IPADDRESS)
                .IsUnicode(false);
        }
    }
}
