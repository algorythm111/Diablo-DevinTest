using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Lookups.Configurations
{
    public class BS__LOOKUP_VALUE_Configuration : EntityTypeConfiguration<BS__LOOKUP_VALUE>
    {
        public BS__LOOKUP_VALUE_Configuration()
        {
            
                Property(e => e.LOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.LOOKUPCATEGORYID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.VALUE)
                .IsUnicode(false);

            
                Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.PARENTLOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                HasMany(e => e.BS__EMS_COMPANY1)
                .WithOptional(e => e.BS__LOOKUP_VALUE1)
                .HasForeignKey(e => e.INCORPSTATELOOKUPID);

            
                HasMany(e => e.BS__EMS_COMPANY2)
                .WithOptional(e => e.BS__LOOKUP_VALUE2)
                .HasForeignKey(e => e.TRADINGEXCHANGELOOKUPID);


            HasMany(e => e.BS__EMS_NQSO_STATE_LIMITATIONS)
            .WithRequired(e => e.BS__LOOKUP_VALUE)
            .HasForeignKey(e => e.LIMITATIONCATEGORYID);


            HasMany(e => e.BS__EMS_NQSO_STATE_LIMITATIONS1)
            .WithRequired(e => e.BS__LOOKUP_VALUE1)
            .HasForeignKey(e => e.STATEID);


            HasMany(e => e.BS__EMS_SECURITIES)
            .WithOptional(e => e.BS__LOOKUP_VALUE)
            .HasForeignKey(e => e.SECURITYTYPELOOKUPID)
            .WillCascadeOnDelete();


            HasMany(e => e.BS__EMS_SECURITY_ISSUE)
            .WithOptional(e => e.BS__LOOKUP_VALUE)
            .HasForeignKey(e => e.SECURITYHOLDERCATEGORYID);


            HasMany(e => e.BS__EMS_SECURITY_ISSUE2)
            .WithOptional(e => e.CERTIFICATELOCATION)
            .HasForeignKey(e => e.CERTIFICATELOCATIONLOOKUPID);


            HasMany(e => e.BS__EMS_WARRANT)
            .WithOptional(e => e.BS__LOOKUP_VALUE)
            .HasForeignKey(e => e.SECURITYHOLDERCATEGORYID);


            HasMany(e => e.EMS_EQUITYHOLDER_DATA)
                .WithOptional(e => e.BS__LOOKUP_VALUE)
                .HasForeignKey(e => e.EXERCISETAXTREATMENTLOOKUPID);

            
                HasMany(e => e.EMS_EQUITYHOLDER)
                .WithOptional(e => e.BS__LOOKUP_VALUE)
                .HasForeignKey(e => e.SECURITYHOLDERCATEGORYID);

            
                HasMany(e => e.EMS_EQUITYHOLDER_DATA1)
                .WithOptional(e => e.BS__LOOKUP_VALUE1)
                .HasForeignKey(e => e.TAXJURISDICTIONID);

            
                HasMany(e => e.EMS_EQUITYHOLDER_DATA2)
                .WithOptional(e => e.BS__LOOKUP_VALUE2)
                .HasForeignKey(e => e.TERMINATIONTYPELOOKUPID);

            
                HasMany(e => e.EMS_EQUITYHOLDER_LOOKUP_CATEG)
                .WithOptional(e => e.BS__LOOKUP_VALUE)
                .WillCascadeOnDelete();

            
                HasMany(e => e.EMS_EQUITYHOLDER_DATA3)
                .WithOptional(e => e.BS__LOOKUP_VALUE3)
                .HasForeignKey(e => e.TAXSTATUSLOOKUPID);


            HasMany(e => e.EMS_FORFEITURE_EXP_PERCENTAGE)
            .WithOptional(e => e.BS__LOOKUP_VALUE)
            .HasForeignKey(e => e.EXPERIENCEGROUPID)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_OPTION_EXPECTED_LIFE)
            .WithOptional(e => e.BS__LOOKUP_VALUE)
            .HasForeignKey(e => e.EXPERIENCEGROUPID)
            .WillCascadeOnDelete();


            HasOptional(e => e.EMS_RECHARGE_ENTITY)
            .WithRequired(e => e.BS__LOOKUP_VALUE)
            .WillCascadeOnDelete();


            HasMany(e => e.ESPP_FORFEITURE_EXP_PERCENTAGE)
            .WithOptional(e => e.BS__LOOKUP_VALUE)
            .HasForeignKey(e => e.EXPERIENCEGROUPID)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_REPORT_AUDIENCE)
                .WithRequired(e => e.BS__LOOKUP_VALUE)
                .WillCascadeOnDelete(false);

            HasMany(e => e.EMS_REPORT_FREQUENCY)
                .WithRequired(e => e.BS__LOOKUP_VALUE)
                .WillCascadeOnDelete(false);

            HasMany(e => e.EMS_TAX_ITEM)
            .WithRequired(e => e.BS__LOOKUP_VALUE)
            .HasForeignKey(e => e.COUNTRYLOOKUPID);


            HasMany(e => e.EMS_TAX_ITEM1)
            .WithOptional(e => e.BS__LOOKUP_VALUE1)
            .HasForeignKey(e => e.DISTRICTORREGIONLOOKUPID);


            HasMany(e => e.BS__LOOKUP_VALUE1)
                .WithOptional(e => e.BS__LOOKUP_VALUE2)
                .HasForeignKey(e => e.PARENTLOOKUPID);


            HasMany(e => e.EMS_TAX_ITEM2)
            .WithOptional(e => e.BS__LOOKUP_VALUE2)
            .HasForeignKey(e => e.STATEORPROVINCELOOKUPID);


            HasMany(e => e.EMS_TRANSACTION_TAX_LIST)
            .WithOptional(e => e.BS__LOOKUP_VALUE)
            .HasForeignKey(e => e.COUNTRYLOOKUPID)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_TRANSACTION_TAX_LIST1)
            .WithOptional(e => e.BS__LOOKUP_VALUE1)
            .HasForeignKey(e => e.DISTRICTORREGIONLOOKUPID);


            HasMany(e => e.EMS_TRANSACTION_TAX_LIST2)
            .WithOptional(e => e.BS__LOOKUP_VALUE2)
            .HasForeignKey(e => e.STATEORPROVINCELOOKUPID);

        }
    }
}
