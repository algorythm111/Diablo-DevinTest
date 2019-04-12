using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_AUTH_Configuration : EntityTypeConfiguration<EMS_COMPANY_AUTH>
    {
        public EMS_COMPANY_AUTH_Configuration()
        {
            
                Property(e => e.AUTHORIZATIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTH1LABEL)
                .IsUnicode(false);

            
                Property(e => e.AUTH1DATATYPE)
                .IsUnicode(false);

            
                Property(e => e.AUTH1DATAFORMAT)
                .IsUnicode(false);

            
                Property(e => e.AUTH2LABEL)
                .IsUnicode(false);

            
                Property(e => e.AUTH2DATATYPE)
                .IsUnicode(false);

            
                Property(e => e.AUTH2DATAFORMAT)
                .IsUnicode(false);

            
                Property(e => e.AUTH3LABEL)
                .IsUnicode(false);

            
                Property(e => e.AUTH3DATATYPE)
                .IsUnicode(false);

            
                Property(e => e.AUTH3DATAFORMAT)
                .IsUnicode(false);

            
                Property(e => e.AUTH4LABEL)
                .IsUnicode(false);

            
                Property(e => e.AUTH4DATATYPE)
                .IsUnicode(false);

            
                Property(e => e.AUTH4DATAFORMAT)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
