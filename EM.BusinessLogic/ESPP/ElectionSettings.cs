using EM.BusinessLogic.ESPP.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ESPP
{
    public class ElectionSettings
    {
        public bool AllowPercentBasedContributions { get; set; }
        public bool AllowAmountBasedContributions { get; set; }
        public decimal? MinimumPercentBasedContribution { get; set; }
        public decimal? MaximumPercentBasedContribution { get; set; }
        public decimal? MinimumAmountBasedContribution { get; set; }
        public decimal? MaximumAmountBasedContribution { get; set; }
        public string PayrollDeductionsPortalInstuctions { get; set; }
        public ESPPPlanMidCycleIncrease MidcycleIncreases { get; set; }
        public ESPPPlanMidCycleDecrease MidcycleDecreases { get; set; }
        public ESPPMidCycleChange MidcycleChanges { get; set; }
        //public bool AllowMidCycleChanges { get; set; }
        public bool EnablePeriodLockout { get; set; }
        public decimal? PurchasePeriodLockoutDays { get; set; }
        public string ShowIncAndDec { get; set; }
        public int? TotalIncreasesAllowed { get; set; }   
        public int? TotalDecreasesAllowed { get; set; }
        public int? TotalChangesAllowed { get; set; }
        public bool AllowWithdrawals { get; set; }
        public bool AllowLockoutWithdrawal { get; set; }
        public bool IncSuspendAsDecrease { get; set; }
        public string LockoutPortalInstructions { get; set; }
        public string WithdrawalPortalInstructions { get; set; }
        public string SuspensionPortalInstruction { get; set; }
        public int? WithdrawBeforeXDays { get; set; }
        public string ApplyMidcycleChangeTo { get; set; }
        //public bool ShowWithdrawMe { get; set; }
        //public bool ShowSuspendContributions { get; set; }
        public ESPPPlanParticpantWdSuspendRefund ParticipantWdContribSuspendOption { get; set; }
    }
}
