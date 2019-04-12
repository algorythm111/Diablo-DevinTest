using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_EQUITYHOLDER_CONTACT_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER_CONTACT>
    {
        public EMS_EQUITYHOLDER_CONTACT_Configuration()
        {
            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.CONTACTTYPECODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FIRSTNAME)
                .IsUnicode(false);

            
                Property(e => e.MIDDLENAME)
                .IsUnicode(false);

            
                Property(e => e.LASTNAME)
                .IsUnicode(false);

            
                Property(e => e.ADDRESSLINE1)
                .IsUnicode(false);

            
                Property(e => e.FIRMNAME)
                .IsUnicode(false);

            
                Property(e => e.DISTRICTORREGION)
                .IsUnicode(false);

            
                Property(e => e.ADDRESSLINE2)
                .IsUnicode(false);

            
                Property(e => e.ADDRESSLINE3)
                .IsUnicode(false);

            
                Property(e => e.CITY)
                .IsUnicode(false);

            
                Property(e => e.STATEORPROVINCECODE)
                .IsUnicode(false);

            
                Property(e => e.COUNTRYCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.POSTALCODE)
                .IsUnicode(false);

            
                Property(e => e.OFFICEPHONE)
                .IsUnicode(false);

            
                Property(e => e.HOMEPHONE)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.CELLPHONE)
                .IsUnicode(false);

            
                Property(e => e.EMAILADDRESS)
                .IsUnicode(false);

            
                Property(e => e.FAXPHONE)
                .IsUnicode(false);
        }
    }
}
