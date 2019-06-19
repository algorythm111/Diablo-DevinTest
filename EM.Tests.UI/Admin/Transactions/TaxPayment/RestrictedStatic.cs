using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.OldPortal;
using EM.Tests.UI.Model.OldPortal.Portfolio;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;

namespace EM.Tests.UI.Admin.Transactions.TaxPayment
{
    /// <summary>
    /// Static test methods, used in various cases
    /// </summary>
    public static class RestrictedStatic
    {
        /// <summary>
        /// Update prepared 'basic' plan which to test-case conditions
        /// </summary>
        /// <param name="planId">Prepared plan ID</param>
        /// <param name="type">Award type (check "Transaction" plan tab)</param>
        /// <param name="taxEvent">Check "Tax Payment" section of tab for award type</param>
        /// <param name="method">Select default method</param>
        /// <param name="additionalMethod">Select additional method (used for some cases)</param>
        public static void PlanPreparation(WebApiClient apiClient, int planId, AwardType type, string taxEvent, TaxPaymentMethod method, TaxPaymentMethod additionalMethod)
        {
            var taxPaymentConfItem = new TaxPaymentConfiguration
            {
                AwardType = type,
                DefaultTaxPaymentMethod = method,
                DefaultTaxPaymentMethodDuringBlackout = method,
                ParticipantTaxPaymentElectionPermitted = true,
                CloseElectionDaysBeforeTaxEvent = 0,
                OpenElectionDaysBeforeTaxEvent = 100,
                TaxEvent = taxEvent,
                TaxPaymentElectionChoices = new List<TaxPaymentMethod>()
            };
            taxPaymentConfItem.TaxPaymentElectionChoices.Add(method);
            taxPaymentConfItem.TaxPaymentElectionChoices.Add(additionalMethod);
            taxPaymentConfItem.TaxPaymentElectionChoices = taxPaymentConfItem.TaxPaymentElectionChoices.Distinct().ToList();

            var plan = apiClient.GetPlan(planId);
            var configuration = plan.FindTaxPaymentConfiguration(type, taxEvent);
            plan.TaxPaymentConfigurations.Remove(configuration);
            plan.TaxPaymentConfigurations.Add(taxPaymentConfItem);
            plan.ReserveShares = new List<ReserveShares> { new ReserveShares { Shares = 1000000, AsOfDate = new DateTime(2001, 1, 1), Comment = "" } };
            apiClient.UpdatePlan(plan).CheckSuccess();
        }

        /// <summary>
        /// At the participant portal, after participans is logged in, select tax payment method for grant, 
        /// defined by grant number/grant ID
        /// </summary>
        /// <param name="tc">Provided TC number</param>
        /// <param name="portal">Provided Participant portal instance (with logged in user)</param>
        /// <param name="taxPaymentMethod">Tax payment method to select in steps</param>
        /// <param name="grantNumber">Grant number</param>
        /// <param name="exceptionTc">Exception test-case ID</param>
        /// 
        /// 
        public static void TestMethod(int tc, PortalTest portal, TaxPaymentMethod taxPaymentMethod, string grantNumber, int exceptionTc, bool is83b = false)
        {
            if (tc == exceptionTc)
                taxPaymentMethod = TaxPaymentMethod.SellToCover;

            //TODO fix Portfoli page load ===

            portal.Dashboard.Reload();
            //var portfolio = portal.Portfolio.Reload(); // TODO error sometimes: [PortfolioPage] Invalid fragment

            new DefaultWait<PortalTest>(portal)
            {
                Timeout = TimeSpan.FromSeconds(30),
                PollingInterval = TimeSpan.FromMilliseconds(500),
                Message = "PortfolioDisplayed",
            }.Until(p => portal.NavBar.PortfolioDisplayed);
            PortfolioPage portfolio = portal.NavBar.Portfolio();

            // =============================

            var grant = portfolio.GetGrant(grantNumber);

            if (is83b)
            {
                Assume.That(grant.TaxElectionOrEditElectionDisplayed, "Bug 34014:UX - \"Tax Election\" button doesn't appear in Portfolio for 83(b) events");
            }

            Assert.That(grant.TaxElectionOrEditElectionDisplayed);
            var electionPage = grant.TaxElectionOrEditElection();

            electionPage.SelectTaxMethod(taxPaymentMethod);
            portfolio = electionPage.Submit();

            grant = portfolio.GetGrant(grantNumber);
            Assert.That(grant.EditElectionDisplayed);
        }

        /// <summary>
        /// Complete 83b event selection for grant and open details
        /// </summary>
        /// <param name="drive">WebDriver instance</param>
        /// <param name="method">Tax payment method, which should be verified (get it from previous test steps)</param>
        /// <param name="grantNumber">Grant number</param>
        /// 
        public static void TestMethodTo83bEvent(ProcessRsEventsPage ProcessRsEventsPage, TaxPaymentMethod method, string grantNumber)
        {
            var listPage = ProcessRsEventsPage.CompleteEvent(RsEventTypes.Event83b, grantNumber);
            var details = listPage.FilterByGrantNumber(grantNumber).OpenTransactionDetails();
            Assert.That(details.GrantNumber, Is.EqualTo(grantNumber));
            Assert.That(details.TaxPaymentMethod, Is.EqualTo(method.GetDescription()));
            // this one could be moved to some another specific place
        }
    }
}
