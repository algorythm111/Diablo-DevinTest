using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_EQUITYHOLDER_DATA_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER_DATA>
    {
        public EMS_EQUITYHOLDER_DATA_Configuration()
        {
            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.RELATIONSHIPTOCOMPANYCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.STATUSCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.NAMEDEXECUTIVE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.INSIDER)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DIRECTOR)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.OWNERSHIPPERCENT)
                .HasPrecision(38, 0);

            
                Property(e => e.OFFICERFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TERMINATIONTYPELOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXERCISETAXTREATMENTLOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXSTATUSLOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXJURISDICTIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.CITIZENSHIPCOUNTRYCODE)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPENSATIONSOURCECOUNTRYCODE)
                .HasPrecision(38, 0);

            
                Property(e => e.EXPATRIATETAXSTATUSLOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.HOMECOUNTRYLOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.HOSTCOUNTRYLOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.ANNUALSALARY)
                .HasPrecision(38, 0);

            
                Property(e => e.SECTION16INSIDER)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FLAG_PARTSRECORD)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.FLAG10B51)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
