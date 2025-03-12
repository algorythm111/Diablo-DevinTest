using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_EQUITYHOLDER_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER>
    {
        public EMS_EQUITYHOLDER_Configuration()
        {
            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.FIRSTNAME)
                .IsUnicode(false);

            Property(e => e.MIDDLENAME)
                .IsUnicode(false);

            Property(e => e.LASTNAME)
                .IsUnicode(false);

            Property(e => e.OWNERNAME)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.TAXGROUPLOOKUPID)
              .HasPrecision(38, 0);

            Property(e => e.EQUITYHOLDERCODE)
                .IsUnicode(false);

            Property(e => e.REFERENCEFIELD)
                .IsUnicode(false);

            Property(e => e.EMAILADDRESS)
                .IsUnicode(false);

            Property(e => e.SECURITYHOLDERGROUP)
                .IsUnicode(false);

            Property(e => e.SECURITYHOLDERCATEGORYID)
                .HasPrecision(38, 0);

            Property(e => e.DERIVEDFROMID)
                .HasPrecision(38, 0);

            Property(e => e.HOLDERTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.SUSPENDVESTUPONTERM)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PARTICIPANTCOMMENT)
                .IsUnicode(false);

            Property(e => e.TRANSFERAGENTACCOUNTNUMBER)
                .IsUnicode(false);

            Property(e => e.NICKNAME)
                .IsUnicode(false);

            Property(e => e.ACCACTIVATIONSETTING)
                .IsUnicode(false);

            Property(e => e.PRECLEARANCEREQD).IsUnicode(false);
            Property(e => e.FINANCIALSPONSOR).IsUnicode(false);

            Property(e => e.PROHIBITESPPLONGSHARES).IsUnicode(false);
            Property(e => e.PROHIBITOPTIONLONGSHARES).IsUnicode(false);
            Property(e => e.PROHIBITRSLONGSHARES).IsUnicode(false);

            HasMany(e => e.BS__EMS_OPTION_GRANT)
                .WithOptional(e => e.EMS_EQUITYHOLDER)
                .WillCascadeOnDelete();

            HasMany(e => e.BS__EMS_SAR)
                .WithOptional(e => e.EMS_EQUITYHOLDER)
                .WillCascadeOnDelete();

            HasMany(e => e.BS__EMS_SECURITY_ISSUE)
                .WithOptional(e => e.EMS_EQUITYHOLDER)
                .WillCascadeOnDelete();

            HasMany(e => e.BS__EMS_WARRANT)
                .WithOptional(e => e.EMS_EQUITYHOLDER)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_AWARD)
                .WithOptional(e => e.EMS_EQUITYHOLDER)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_COMPANY_AUTH_USER)
                .WithOptional(e => e.EMS_EQUITYHOLDER)
                .WillCascadeOnDelete();

            //HasOptional(e => e.EMS_OPTIONEE_USER_CODES)
            //    .WithRequired(e => e.EMS_EQUITYHOLDER)
            //    .WillCascadeOnDelete();

            HasMany(e => e.EMS_RS_AWARD)
                .WithOptional(e => e.EMS_EQUITYHOLDER)
                .WillCascadeOnDelete();

            //HasMany(e => e.EMS_SERVICE_PERIOD_OVERRIDE)
            //    .WithOptional(e => e.EMS_EQUITYHOLDER)
            //    .WillCascadeOnDelete();

            HasMany(e => e.EMS_TRANCHE_ACCELERATION)
                .WithOptional(e => e.EMS_EQUITYHOLDER)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_EQUITYHOLDER1)
                .WithOptional(e => e.EMS_EQUITYHOLDER2)
                .HasForeignKey(e => e.DERIVEDFROMID)
                .WillCascadeOnDelete();

            //HasMany(e => e.ESPP_DISPOSITIONS)
            //    .WithOptional(e => e.EMS_EQUITYHOLDER)
            //    .WillCascadeOnDelete();

            //HasOptional(e => e.ESPP_EMPLOYEE_ACCOUNT)
            //    .WithRequired(e => e.EMS_EQUITYHOLDER)
            //    .WillCascadeOnDelete();

            //HasOptional(e => e.ESPP_EMPLOYEE_DATA)
            //    .WithRequired(e => e.EMS_EQUITYHOLDER)
            //    .WillCascadeOnDelete();

            //HasMany(e => e.ESPP_EMPLOYEE_TRANSACTION)
            //    .WithOptional(e => e.EMS_EQUITYHOLDER)
            //    .WillCascadeOnDelete();

            HasMany(e => e.EMS_EQUITYHOLDER_GROUP)
                .WithRequired(g => g.HEADEQUITYHOLDER)
                .HasForeignKey(g => g.HEADEQUITYHOLDERID)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_EQUITYHOLDER_GROUP_MEMBERSHIPS)
                .WithRequired(m => m.EMS_EQUITYHOLDER)
                .HasForeignKey(m => m.EQUITYHOLDERID)
                .WillCascadeOnDelete();

            HasMany(e => e.EQUITYHOLDER_COMPANY_CONTACTS)
                .WithRequired(m => m.EMS_EQUITYHOLDER)
                .HasForeignKey(m => m.EQUITYHOLDERID)
                .WillCascadeOnDelete();
        }
    }
}
