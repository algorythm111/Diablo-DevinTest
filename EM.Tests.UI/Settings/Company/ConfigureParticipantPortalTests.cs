using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Company;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Settings.Company
{
    public class ConfigureParticipantPortalTests : BaseDiabloTempCompanyTest
    {
        [Priority(4)]
        [Test, Order(1)]
        public void ConfigureParticipantPortalToShowNoTabsTest_TC18464()
        {
            var activityStartDate = new DateTime(2012, 1, 1);

            CompanyConfigurePortal.Reload();
            CompanyConfigurePortal.EnterDisplayLine1("Diablo Automation");
            CompanyConfigurePortal.EnterDisplayLine2("Grants");
            CompanyConfigurePortal.EnterDisplayLine3("ESPP");
            CompanyConfigurePortal.EnterMessage("Testing Message");
            CompanyConfigurePortal.ActivityStartDate = DiabloHelper.Date(activityStartDate);
            CompanyConfigurePortal.DisplayEstimatedValueColumn = false;
            CompanyConfigurePortal.DisplayFMVEstimatedValueColumnHeader = false;
            CompanyConfigurePortal.ShowActionsWidget = false;
            CompanyConfigurePortal.ShowActivityWidget = false;
            CompanyConfigurePortal.ShowChartWidget = false;
            CompanyConfigurePortal.ShowCustomDatesForStatements = false;
            CompanyConfigurePortal.ShowESPPTab = false;
            CompanyConfigurePortal.ShowNewsAndUpdatesWidget = false;
            CompanyConfigurePortal.ShowPortfolioTab = false;
            CompanyConfigurePortal.ShowRSTaxElectionWizard = false;
            CompanyConfigurePortal.ShowSharesIssuedTab = false;
            CompanyConfigurePortal.ShowTransactionsTab = false;
            CompanyConfigurePortal.UseMarketPrice = false;
            CompanyConfigurePortal.UseSpread = true;
            CompanyConfigurePortal.EnableESSPPartSummary = false;
            CompanyConfigurePortal.EnableExerciseStatement = false;
            CompanyConfigurePortal.EnableExerciseVisibility = false;
            CompanyConfigurePortal.EnableFMVModeler = false;
            CompanyConfigurePortal.EnableFMVPortfolioInDetailsSummary = false;
            CompanyConfigurePortal.EnableOptionsOutstandInTheMoney = false;
            CompanyConfigurePortal.EnableOptionsSARExercise = false;
            CompanyConfigurePortal.EnableParticipantHoldings = false;
            CompanyConfigurePortal.EnablePortfolioStatement = false;
            CompanyConfigurePortal.EnablePublicCompanyExerciseWizard = false;
            CompanyConfigurePortal.EnableReleaseSummary = false;
            CompanyConfigurePortal.EnableRestrictedBasedAwardTransaction = false;
            CompanyConfigurePortal.EnableTaxForm6039Form3921ISOExercises = false;
            CompanyConfigurePortal.EnableTaxForm6039Form3922ESPPTransactions = false;
            CompanyConfigurePortal.PaymentInstructionsForEmployeeExercise = "Exercise Test Instructions";
            CompanyConfigurePortal.SharesOwnedTabText = "Blocked Shares Issued Tab";
            CompanyConfigurePortal.OptionsVestedExercisable = "Vest Exer";
            CompanyConfigurePortal.OptionsUnvestedExercisable = "UnVest Exer";
            CompanyConfigurePortal.OptionsUnvested = "Unvest Opt";
            CompanyConfigurePortal.OptionsExercisePending = "Exer Pend";
            CompanyConfigurePortal.AwardsUnvested = "Unvest Awr";
            CompanyConfigurePortal.AwardsReleaseable = "Rel Awards";
            CompanyConfigurePortal.AwardsDeferredVested = "Awards Def";
            CompanyConfigurePortal.AwardsEarnablePerf = "Earn Perf AW";
            CompanyConfigurePortal.OptionsEarnablePerf = "Earn Perf Gr";
            CompanyConfigurePortal.OptionsPerfExercisable = "Perf Gr Ex";
            CompanyConfigurePortal.SharesOwnedRsa = "Res Shr Awards";
            CompanyConfigurePortal.SharesOwned = "Shares";
            CompanyActions.Save().Close();

            CompanyConfigurePortal.Reload();
            Assert.AreEqual("Diablo Automation", CompanyConfigurePortal.DisplayLine1);
            Assert.AreEqual("Grants", CompanyConfigurePortal.DisplayLine2);
            Assert.AreEqual("ESPP", CompanyConfigurePortal.DisplayLine3);
            //Assert.AreEqual(companyPortalConfiguration.companyLogo.Message, "Testing Message");
            Assert.AreEqual(activityStartDate, DiabloHelper.ParseDate(CompanyConfigurePortal.ActivityStartDate));
            Assert.False(CompanyConfigurePortal.DisplayEstimatedValueColumn);
            Assert.False(CompanyConfigurePortal.DisplayFMVEstimatedValueColumnHeader);
            Assert.False(CompanyConfigurePortal.EnableESSPPartSummary);
            Assert.False(CompanyConfigurePortal.EnableExerciseStatement);
            Assert.False(CompanyConfigurePortal.EnableExerciseVisibility);
            Assert.False(CompanyConfigurePortal.EnableFMVModeler);
            Assert.False(CompanyConfigurePortal.EnableFMVPortfolioInDetailsSummary);
            Assert.False(CompanyConfigurePortal.EnableOptionsOutstandInTheMoney);
            Assert.False(CompanyConfigurePortal.EnableOptionsSARExercise);
            Assert.False(CompanyConfigurePortal.EnableParticipantHoldings);
            Assert.False(CompanyConfigurePortal.EnablePortfolioStatement);
            Assert.False(CompanyConfigurePortal.EnablePublicCompanyExerciseWizard);
            Assert.False(CompanyConfigurePortal.EnableReleaseSummary);
            Assert.False(CompanyConfigurePortal.EnableRestrictedBasedAwardTransaction);
            Assert.False(CompanyConfigurePortal.EnableTaxForm6039Form3921ISOExercises);
            Assert.False(CompanyConfigurePortal.EnableTaxForm6039Form3922ESPPTransactions);
            //Assert.AreEqual(companyPortalConfiguration.dashboardSettings.PaymentInstructionsForEmployeeExercise, "Exercise Test Instructions");
            Assert.AreEqual("Blocked Shares Issued Tab", CompanyConfigurePortal.SharesOwnedTabText);
            Assert.False(CompanyConfigurePortal.ShowActionsWidget);
            Assert.False(CompanyConfigurePortal.ShowActivityWidget);
            Assert.False(CompanyConfigurePortal.ShowChartWidget);
            Assert.False(CompanyConfigurePortal.ShowCustomDatesForStatements);
            Assert.False(CompanyConfigurePortal.ShowESPPTab);
            Assert.False(CompanyConfigurePortal.ShowNewsAndUpdatesWidget);
            Assert.False(CompanyConfigurePortal.ShowPortfolioTab);
            Assert.False(CompanyConfigurePortal.ShowRSTaxElectionWizard);
            Assert.False(CompanyConfigurePortal.ShowSharesIssuedTab);
            Assert.False(CompanyConfigurePortal.ShowTransactionsTab);
            Assert.False(CompanyConfigurePortal.UseMarketPrice);
            Assert.True(CompanyConfigurePortal.UseSpread);
            Assert.AreEqual("Vest Exer", CompanyConfigurePortal.OptionsVestedExercisable);
            Assert.AreEqual("UnVest Exer", CompanyConfigurePortal.OptionsUnvestedExercisable);
            Assert.AreEqual("Unvest Opt", CompanyConfigurePortal.OptionsUnvested);
            Assert.AreEqual("Exer Pend", CompanyConfigurePortal.OptionsExercisePending);
            Assert.AreEqual("Unvest Awr", CompanyConfigurePortal.AwardsUnvested);
            Assert.AreEqual("Rel Awards", CompanyConfigurePortal.AwardsReleaseable);
            Assert.AreEqual("Awards Def", CompanyConfigurePortal.AwardsDeferredVested);
            Assert.AreEqual("Earn Perf AW", CompanyConfigurePortal.AwardsEarnablePerf);
            Assert.AreEqual("Earn Perf Gr", CompanyConfigurePortal.OptionsEarnablePerf);
            Assert.AreEqual("Perf Gr Ex", CompanyConfigurePortal.OptionsPerfExercisable);
            Assert.AreEqual("Res Shr Awards", CompanyConfigurePortal.SharesOwnedRsa);
            Assert.AreEqual("Shares", CompanyConfigurePortal.SharesOwned);
        }

        [Priority(4)]
        [Test, Order(2)]
        public void ConfigureParticipantPortalToShowAllTabsTest_TC18465()
        {
            var activityStartDate = new DateTime(2014, 6, 15);

            CompanyConfigurePortal.Reload();
            CompanyConfigurePortal.EnterDisplayLine1("Diablo Update Automation");
            CompanyConfigurePortal.EnterDisplayLine2("Awards");
            CompanyConfigurePortal.EnterDisplayLine3("Options");
            CompanyConfigurePortal.EnterMessage("Testing Update to Message");
            CompanyConfigurePortal.ActivityStartDate = DiabloHelper.Date(activityStartDate);
            CompanyConfigurePortal.DisplayEstimatedValueColumn = true;
            CompanyConfigurePortal.DisplayFMVEstimatedValueColumnHeader = true;
            CompanyConfigurePortal.ShowActionsWidget = true;
            CompanyConfigurePortal.ShowActivityWidget = true;
            CompanyConfigurePortal.ShowChartWidget = true;
            CompanyConfigurePortal.ShowCustomDatesForStatements = true;
            CompanyConfigurePortal.ShowESPPTab = true;
            CompanyConfigurePortal.ShowNewsAndUpdatesWidget = true;
            CompanyConfigurePortal.ShowPortfolioTab = true;
            CompanyConfigurePortal.ShowRSTaxElectionWizard = true;
            CompanyConfigurePortal.ShowSharesIssuedTab = true;
            CompanyConfigurePortal.ShowTransactionsTab = true;
            CompanyConfigurePortal.UseMarketPrice = false;
            CompanyConfigurePortal.UseSpread = true;
            CompanyConfigurePortal.EnableESSPPartSummary = true;
            CompanyConfigurePortal.EnableExerciseStatement = true;
            CompanyConfigurePortal.EnableExerciseVisibility = true;
            CompanyConfigurePortal.EnableFMVModeler = true;
            CompanyConfigurePortal.EnableFMVPortfolioInDetailsSummary = true;
            CompanyConfigurePortal.EnableOptionsOutstandInTheMoney = true;
            CompanyConfigurePortal.EnableOptionsSARExercise = true;
            CompanyConfigurePortal.EnableParticipantHoldings = true;
            CompanyConfigurePortal.EnablePortfolioStatement = true;
            CompanyConfigurePortal.EnablePublicCompanyExerciseWizard = true;
            CompanyConfigurePortal.EnableReleaseSummary = true;
            CompanyConfigurePortal.EnableRestrictedBasedAwardTransaction = true;
            CompanyConfigurePortal.EnableTaxForm6039Form3921ISOExercises = true;
            CompanyConfigurePortal.EnableTaxForm6039Form3922ESPPTransactions = true;
            CompanyConfigurePortal.PaymentInstructionsForEmployeeExercise = "Exercise Update Test Instructions";
            CompanyConfigurePortal.SharesOwnedTabText = "Shares Issued Tab";
            CompanyConfigurePortal.OptionsVestedExercisable = "Exer Vest";
            CompanyConfigurePortal.OptionsUnvestedExercisable = "Exer Unvest";
            CompanyConfigurePortal.OptionsUnvested = "Opt Unvest";
            CompanyConfigurePortal.OptionsExercisePending = "Exer Pend Update";
            CompanyConfigurePortal.AwardsUnvested = "Unvest Awr Update";
            CompanyConfigurePortal.AwardsReleaseable = "Rel Awards Update";
            CompanyConfigurePortal.AwardsDeferredVested = "Awards Def Update";
            CompanyConfigurePortal.AwardsEarnablePerf = "Earn Perf AW Update";
            CompanyConfigurePortal.OptionsEarnablePerf = "Earn Perf Gr Update";
            CompanyConfigurePortal.OptionsPerfExercisable = "Perf Gr Ex Update";
            CompanyConfigurePortal.SharesOwnedRsa = "Res Shr Awards Update";
            CompanyConfigurePortal.SharesOwned = "Shares Update";
            CompanyActions.Save().Close();

            CompanyConfigurePortal.Reload();
            Assert.AreEqual("Diablo Update Automation", CompanyConfigurePortal.DisplayLine1);
            Assert.AreEqual("Awards", CompanyConfigurePortal.DisplayLine2);
            Assert.AreEqual("Options", CompanyConfigurePortal.DisplayLine3);
            //Assert.AreEqual(companyPortalConfiguration.companyLogo.Message, "Testing Update to Message");
            Assert.AreEqual(activityStartDate, DiabloHelper.ParseDate(CompanyConfigurePortal.ActivityStartDate));
            Assert.True(CompanyConfigurePortal.DisplayEstimatedValueColumn);
            Assert.True(CompanyConfigurePortal.DisplayFMVEstimatedValueColumnHeader);
            Assert.True(CompanyConfigurePortal.EnableESSPPartSummary);
            Assert.True(CompanyConfigurePortal.EnableExerciseStatement);
            Assert.True(CompanyConfigurePortal.EnableExerciseVisibility);
            Assert.True(CompanyConfigurePortal.EnableFMVModeler);
            Assert.True(CompanyConfigurePortal.EnableFMVPortfolioInDetailsSummary);
            Assert.True(CompanyConfigurePortal.EnableOptionsOutstandInTheMoney);
            Assert.True(CompanyConfigurePortal.EnableOptionsSARExercise);
            Assert.True(CompanyConfigurePortal.EnableParticipantHoldings);
            Assert.True(CompanyConfigurePortal.EnablePortfolioStatement);
            Assert.True(CompanyConfigurePortal.EnablePublicCompanyExerciseWizard);
            Assert.True(CompanyConfigurePortal.EnableReleaseSummary);
            Assert.True(CompanyConfigurePortal.EnableRestrictedBasedAwardTransaction);
            Assert.True(CompanyConfigurePortal.EnableTaxForm6039Form3921ISOExercises);
            Assert.True(CompanyConfigurePortal.EnableTaxForm6039Form3922ESPPTransactions);
            //Assert.AreEqual("Exercise Update Test Instructions", companyPortalConfiguration.dashboardSettings.PaymentInstructionsForEmployeeExercise);
            Assert.AreEqual("Shares Issued Tab", CompanyConfigurePortal.SharesOwnedTabText);
            Assert.True(CompanyConfigurePortal.ShowActionsWidget);
            Assert.True(CompanyConfigurePortal.ShowActivityWidget);
            Assert.True(CompanyConfigurePortal.ShowChartWidget);
            Assert.True(CompanyConfigurePortal.ShowCustomDatesForStatements);
            Assert.True(CompanyConfigurePortal.ShowESPPTab);
            Assert.True(CompanyConfigurePortal.ShowNewsAndUpdatesWidget);
            Assert.True(CompanyConfigurePortal.ShowPortfolioTab);
            Assert.True(CompanyConfigurePortal.ShowRSTaxElectionWizard);
            Assert.True(CompanyConfigurePortal.ShowSharesIssuedTab);
            Assert.True(CompanyConfigurePortal.ShowTransactionsTab);
            Assert.False(CompanyConfigurePortal.UseMarketPrice);
            Assert.True(CompanyConfigurePortal.UseSpread);
            Assert.AreEqual("Exer Vest", CompanyConfigurePortal.OptionsVestedExercisable);
            Assert.AreEqual("Exer Unvest", CompanyConfigurePortal.OptionsUnvestedExercisable);
            Assert.AreEqual("Opt Unvest", CompanyConfigurePortal.OptionsUnvested);
            Assert.AreEqual("Exer Pend Update", CompanyConfigurePortal.OptionsExercisePending);
            Assert.AreEqual("Unvest Awr Update", CompanyConfigurePortal.AwardsUnvested);
            Assert.AreEqual("Rel Awards Update", CompanyConfigurePortal.AwardsReleaseable);
            Assert.AreEqual("Awards Def Update", CompanyConfigurePortal.AwardsDeferredVested);
            Assert.AreEqual("Earn Perf AW Update", CompanyConfigurePortal.AwardsEarnablePerf);
            Assert.AreEqual("Earn Perf Gr Update", CompanyConfigurePortal.OptionsEarnablePerf);
            Assert.AreEqual("Perf Gr Ex Update", CompanyConfigurePortal.OptionsPerfExercisable);
            Assert.AreEqual("Res Shr Awards Update", CompanyConfigurePortal.SharesOwnedRsa);
            Assert.AreEqual("Shares Update", CompanyConfigurePortal.SharesOwned);
        }
    }
}
