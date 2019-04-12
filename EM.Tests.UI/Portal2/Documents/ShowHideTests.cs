using NUnit.Framework;

namespace EM.Tests.UI.Portal2.Documents
{
    public class ShowHideTests : BasePortal2Test
    {
        // Execute these tests on a temporary company
        public ShowHideTests() : base(nameof(ShowHideTests)) { }

        [Test]
        public void StatementsShowCustomDates([Values] bool showHide)
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.StatementsSettings.ShowParticipantHoldings = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowCustomDatesForStatements = showHide;
            ApiClient.UpdateCompany(company);

            Page.Documents.Reload();

            Assert.That(Page.Documents.StartDateDisplayed, Is.EqualTo(showHide));
            Assert.That(Page.Documents.EndDateDisplayed, Is.EqualTo(showHide));
        }

        [TestCase("ShowPortfolioStatement", "PortfolioStatementDisplayed", true)]
        [TestCase("ShowPortfolioStatement", "PortfolioStatementDisplayed", false)]

        [TestCase("ShowParticipantHoldings", "HoldingStatementDisplayed", true)]
        [TestCase("ShowParticipantHoldings", "HoldingStatementDisplayed", false)]

        [TestCase("ShowRestrictedBasedAwardTransaction", "RsuStatementDisplayed", true)]
        [TestCase("ShowRestrictedBasedAwardTransaction", "RsuStatementDisplayed", false)]

        [TestCase("ShowExerciseStatement", "ExerciseStatementDisplayed", true)]
        [TestCase("ShowExerciseStatement", "ExerciseStatementDisplayed", false)]

        [TestCase("ShowESSPPartSummary", "EsppPartSumStatementDisplayed", true)]
        [TestCase("ShowESSPPartSummary", "EsppPartSumStatementDisplayed", false)]

        [TestCase("ShowOptionsSARExercise", "OptionSARExercisesStatementDisplayed", true)]
        [TestCase("ShowOptionsSARExercise", "OptionSARExercisesStatementDisplayed", false)]

        [TestCase("ShowOptionsOutstandInTheMoney", "OptOutstandInTheMoneyStatementDisplayed", true)]
        [TestCase("ShowOptionsOutstandInTheMoney", "OptOutstandInTheMoneyStatementDisplayed", false)]

        [TestCase("ShowReleaseSummary", "ReleaseSummaryStatementDisplayed", true)]
        [TestCase("ShowReleaseSummary", "ReleaseSummaryStatementDisplayed", false)]
        public void StatementsShowHide(string statementsSettingsPropertyName, string pageObjectPropertyName, bool showHide)
        {
            var company = ApiClient.GetCompany(CompanyId);
            var statementsSettings = company.ParticipantPortalConfiguration.StatementsSettings;
            statementsSettings.GetType().GetProperty(statementsSettingsPropertyName).SetValue(statementsSettings, showHide);
            ApiClient.UpdateCompany(company);

            Page.Documents.Reload();
            var value = Page.Documents.GetType().GetProperty(pageObjectPropertyName).GetValue(Page.Documents);
            Assert.That(value, Is.EqualTo(showHide));
        }

        [Test]
        public void StatementsHideAll()
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.StatementsSettings.ShowESSPPartSummary = false;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowExerciseStatement = false;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowOptionsOutstandInTheMoney = false;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowOptionsSARExercise = false;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowParticipantHoldings = false;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowPortfolioStatement = false;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowReleaseSummary = false;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowRestrictedBasedAwardTransaction = false;
            ApiClient.UpdateCompany(company);

            Page.Documents.Reload();
            Assert.That(Page.Documents.StatementsCardDisplayed, Is.False);
        }

        [Test]
        public void TaxStatementsShowHide([Values] bool showHide)
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.StatementsSettings.ShowTaxForm6039Form3921ISOExercises = showHide;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowTaxForm6039Form3922ESPPTransactions = showHide;
            ApiClient.UpdateCompany(company);

            Page.Documents.Reload();
            Assert.That(Page.Documents.TaxStatementsCardDisplayed, Is.EqualTo(showHide));
        }
    }
}
