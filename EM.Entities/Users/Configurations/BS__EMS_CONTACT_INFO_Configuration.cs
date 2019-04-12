using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class BS__EMS_CONTACT_INFO_Configuration : EntityTypeConfiguration<BS__EMS_CONTACT_INFO>
    {
        public BS__EMS_CONTACT_INFO_Configuration()
        {
            
                Property(e => e.CONTACTINFOID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.FIRSTNAME)
                .IsUnicode(false);

            
                Property(e => e.LASTNAME)
                .IsUnicode(false);

            
                Property(e => e.MIDDLEINITIAL)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FIRMNAME)
                .IsUnicode(false);

            
                Property(e => e.ADDRESSLINE1)
                .IsUnicode(false);

            
                Property(e => e.ADDRESSLINE2)
                .IsUnicode(false);

            
                Property(e => e.CITY)
                .IsUnicode(false);

            
                Property(e => e.STATE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.COUNTRY)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ZIPCODE)
                .IsUnicode(false);

            
                Property(e => e.OFFICEPHONE)
                .IsUnicode(false);

            
                Property(e => e.HOMEPHONE)
                .IsUnicode(false);

            
                Property(e => e.CELLPHONE)
                .IsUnicode(false);

            
                Property(e => e.FAXPHONE)
                .IsUnicode(false);

            
                Property(e => e.EMAILADDRESS)
                .IsUnicode(false);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.TITLE)
                .IsUnicode(false);

            
                Property(e => e.PROFESSIONALDESIGNATION)
                .IsUnicode(false);

            
                HasMany(e => e.BS__EMS_COMPANY)
                .WithOptional(e => e.BS__EMS_CONTACT_INFO)
                .HasForeignKey(e => e.PRIMARYCONTACTID);
        }
    }
}
