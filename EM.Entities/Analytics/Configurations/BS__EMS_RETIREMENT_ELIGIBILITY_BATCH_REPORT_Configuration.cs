using EM.BusinessLogic.CapControls.Enum;
using EM.Entities.ParticipantAttribute;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Analytics.Configurations
{
    public class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT_Configuration : EntityTypeConfiguration<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT>
    {
        public BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT_Configuration()
        {
            //Table and key mappings
            ToTable("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT");

            Property(x => x.BATCHNO)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(x => x.GRANTNO)
                .IsRequired();

            Property(x => x.REDATE)
                .IsOptional();

            Property(x => x.TAXATIONREDATE)
                .IsOptional();

            Property(x => x.PARTICIPANTID)
                .IsOptional();

            Property(x => x.RULEUID)
                .IsOptional();

            Property(x => x.TAXATIONRULEUID)
                .IsOptional();

            HasRequired(x => x.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
                .WithMany(u => u.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT)
                .HasForeignKey(x => x.BATCHNO)
                .WillCascadeOnDelete(true);

            HasRequired(x => x.EMS_EQUITYHOLDER)
                .WithMany(u => u.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT)
                .HasForeignKey(x => x.PARTICIPANTID)
                .WillCascadeOnDelete(true);

            HasRequired(x => x.BS__EMS_COMPANY_RULE_RE)
                .WithMany(u => u.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT_RE)
                .HasForeignKey(x => x.RULEUID)
                .WillCascadeOnDelete(false);

            HasRequired(x => x.BS__EMS_COMPANY_RULE_TAXRE)
                .WithMany(u => u.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT_TAXRE)
                .HasForeignKey(x => x.TAXATIONRULEUID)
                .WillCascadeOnDelete(false);
        }
    }
}
