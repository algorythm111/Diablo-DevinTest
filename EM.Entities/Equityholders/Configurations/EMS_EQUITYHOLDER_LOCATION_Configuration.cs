using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_EQUITYHOLDER_LOCATION_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER_LOCATION>
    {
        public EMS_EQUITYHOLDER_LOCATION_Configuration()
        {
            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.LOCATIONTYPECODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ADDRESSLINE1)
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

            
                Property(e => e.CELLPHONE)
                .IsUnicode(false);

            
                Property(e => e.FAXPHONE)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.FLAG_PARTSRECORD)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.ADDRESSLINE4)
                .IsUnicode(false);

                Property(e => e.TAXGROUPLOOKUPID)
                .HasPrecision(38, 0);
        }
    }
}
