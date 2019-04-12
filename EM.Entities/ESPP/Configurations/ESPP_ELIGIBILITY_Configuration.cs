using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_ELIGIBILITY_Configuration : EntityTypeConfiguration<ESPP_ELIGIBILITY>
    {
        public ESPP_ELIGIBILITY_Configuration()
        {
            
                Property(e => e.ELIGIBILITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERCODE)
                .IsUnicode(false);

            
                Property(e => e.FIRSTNAME)
                .IsUnicode(false);

            
                Property(e => e.MIDDLENAME)
                .IsUnicode(false);

            
                Property(e => e.LASTNAME)
                .IsUnicode(false);

            
                Property(e => e.OWNERNAME)
                .IsUnicode(false);

            
                Property(e => e.ADDRESSLINE1)
                .IsUnicode(false);

            
                Property(e => e.ADDRESSLINE2)
                .IsUnicode(false);

            
                Property(e => e.ADDRESSLINE3)
                .IsUnicode(false);

            
                Property(e => e.DISTRICTORREGION)
                .IsUnicode(false);

            
                Property(e => e.CITY)
                .IsUnicode(false);

            
                Property(e => e.STATEORPROVINCECODE)
                .IsUnicode(false);

            
                Property(e => e.POSTALCODE)
                .IsUnicode(false);

            
                Property(e => e.COUNTRYCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.OFFICEPHONE)
                .IsUnicode(false);

            
                Property(e => e.HOMEPHONE)
                .IsUnicode(false);

            
                Property(e => e.FAXPHONE)
                .IsUnicode(false);

            
                Property(e => e.EMAILADDRESS)
                .IsUnicode(false);

            
                Property(e => e.RELATIONSHIPTOCOMPANYCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TERMINATIONTYPE)
                .IsUnicode(false);

            
                Property(e => e.INSIDERFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.OFFICERFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DIRECTORFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.NAMEDEXECUTIVEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.MORETHAN10PERCENTOWNERFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CITIZENSHIPCOUNTRYCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.COMPSOURCECOUNTRYCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.EXPATRIATETAXSTATUS)
                .IsUnicode(false);

            
                Property(e => e.JOBTITLE)
                .IsUnicode(false);

            
                Property(e => e.DEPARTMENT)
                .IsUnicode(false);

            
                Property(e => e.SECTION)
                .IsUnicode(false);

            
                Property(e => e.BRANCHLOCATION)
                .IsUnicode(false);

            
                Property(e => e.EXERCISETAXTREATMENT)
                .IsUnicode(false);

            
                Property(e => e.LINEITEM)
                .IsUnicode(false);

            
                Property(e => e.SUBSIDIARYCODE)
                .IsUnicode(false);

            
                Property(e => e.USERCODE1)
                .IsUnicode(false);

            
                Property(e => e.ENROLLMENTNUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.ELIGIBILITYSTATUS)
                .HasPrecision(38, 0);

            
                Property(e => e.ESPPCONTRIBUTIONGROUP)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTHUSERDEFINEDFIELD1)
                .IsUnicode(false);

            
                Property(e => e.AUTHUSERDEFINEDFIELD2)
                .IsUnicode(false);

            
                Property(e => e.AUTHUSERDEFINEDFIELD3)
                .IsUnicode(false);

            
                Property(e => e.AUTHUSERDEFINEDFIELD4)
                .IsUnicode(false);

            
                Property(e => e.SECTION16INSIDER)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.ENROLLMENTPERIODID)
                .HasPrecision(38, 0);

                Property(e => e.OFFERINGPERIODID)
                .HasPrecision(38, 0);


            HasMany(e => e.EMS_COMPANY_AUTH_USER)
                .WithOptional(e => e.ESPP_ELIGIBILITY)
                .WillCascadeOnDelete();
        }
    }
}
