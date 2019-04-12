using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_SSO_PROVIDER_Configuration : EntityTypeConfiguration<EMS_SSO_PROVIDER>
    {
        public EMS_SSO_PROVIDER_Configuration()
        {
            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.UNIQUENAMEIDENTIFIER)
                .IsUnicode(false);

            
                Property(e => e.ISENABLED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.IMPLEMENTATION)
                .IsUnicode(false);

            
                Property(e => e.IDENTITYPROVIDERURL)
                .IsUnicode(false);

            
                Property(e => e.SESSIONENDURL)
                .IsUnicode(false);

            
                Property(e => e.AUTHFAILURL)
                .IsUnicode(false);

            
                Property(e => e.ENCRYPTIONMETHOD)
                .IsUnicode(false);

            
                Property(e => e.SECONDSUNTILTOKENEXPIRES)
                .HasPrecision(38, 0);

            
                Property(e => e.CERTIFICATE)
                .IsUnicode(false);

            
                Property(e => e.CERTIFICATE2)
                .IsUnicode(false);

            
                Property(e => e.COMPANYATTRIBUTENAME)
                .IsUnicode(false);

            
                Property(e => e.ROLEATTRIBUTENAME)
                .IsUnicode(false);

            
                Property(e => e.USERATTRIBUTENAME)
                .IsUnicode(false);

            
                Property(e => e.FEDERATIONIDEASIFIELD)
                .IsUnicode(false);

            
                Property(e => e.ISPRIVATEPROVIDERFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.NOTES)
                .IsUnicode(false);

            
                Property(e => e.PRIVATECERTID)
                .HasPrecision(38, 0);

            
                Property(e => e.LOCATIONOFUSER)
                .IsUnicode(false);

            
                Property(e => e.LOCATIONOFCOMPANY)
                .IsUnicode(false);

            
                HasMany(e => e.EMS_SSO_FEDERATIONID_MAP)
                .WithRequired(e => e.EMS_SSO_PROVIDER)
                .HasForeignKey(e => e.PROVIDERID);
        }
    }
}
