using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class BS__EMS_SECURITY_ISSUE_Configuration : EntityTypeConfiguration<BS__EMS_SECURITY_ISSUE>
    {
        public BS__EMS_SECURITY_ISSUE_Configuration()
        {
            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYISSUEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.NUMBEROFSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.EXERCISEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHAREPRICE)
                .HasPrecision(18, 6);

            
                Property(e => e.CERTIFICATENUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.WARRANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.ISSUETYPECODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TREASURYSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.COSTBASIS)
                .HasPrecision(38, 0);

            
                Property(e => e.REPURCHASEREFERENCEID)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSFERREFERENCEID)
                .HasPrecision(38, 0);

            
                Property(e => e.REGISTEREDNAME)
                .IsUnicode(false);

            
                Property(e => e.CANCELLATIONREFERENCEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SEARCHFIELD)
                .IsUnicode(false);

            
                Property(e => e.SECURITYHOLDERCATEGORYID)
                .HasPrecision(38, 0);

            
                Property(e => e.VESTINGTEMPLATEID)
                .HasPrecision(38, 0);

            
                Property(e => e.VESTINGSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.VARIABLEOPTIONSCHEDID)
                .HasPrecision(38, 0);

            
                Property(e => e.TAKEN83BELECTION)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.RSCANCELLATIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVIDENDXACTID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMMENTS)
                .IsUnicode(false);

            
                HasMany(e => e.BS__EMS_SAR_EXERCISE)
                .WithOptional(e => e.BS__EMS_SECURITY_ISSUE)
                .WillCascadeOnDelete();

            
                HasMany(e => e.EMS_LTEIP_AWARD_PAYOUT)
                .WithOptional(e => e.BS__EMS_SECURITY_ISSUE)
                .WillCascadeOnDelete();
        }
    }
}
