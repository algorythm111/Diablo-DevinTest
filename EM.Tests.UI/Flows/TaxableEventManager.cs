using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;

namespace EM.Tests.UI.Flows
{
    public class TaxableEventManager
    {
        private IWebDriver Driver { get; }
        private ProcessPerformanceEvents ProcessPerformanceEvents { get; }
        private ProcessRsEventsPage ProcessRsEventsPage { get; }
        private NewOptionExercisePage NewOptionExercisePage { get; }

        public TaxableEventManager(IWebDriver driver, ILoadableComponent securedPage)
        {
            Driver = driver;
            ProcessPerformanceEvents = new ProcessPerformanceEvents(driver, securedPage);
            ProcessRsEventsPage = new ProcessRsEventsPage(driver, securedPage);
            NewOptionExercisePage = new NewOptionExercisePage(driver, securedPage);
        }

        public void ProcessAllTaxableEvents(string equityHolderCode, AwardType awardType, string awardNumber)
        {
            if (awardType.IsBankingModel())
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(awardNumber, 100);
            }

            if (awardType == AwardType.PNQ)
                ProcessPerformanceEvents.Load().PerformanceNqVesting(awardNumber);
            else if (awardType.IsPerformance())
            {
                if (awardType.IsBankingModel())
                {
                    if (awardType.IsCashSettled())
                        ProcessPerformanceEvents.Load().CpsuPayoutWithReleaseBanking(awardNumber);
                    else
                        ProcessPerformanceEvents.Load().VestWithReleaseBanking(awardNumber);
                }
                else
                {
                    if (awardType.IsCashSettled())
                        ProcessPerformanceEvents.Load().CpsuPayoutWithReleaseMultiplier(awardNumber, 100);
                    else
                        ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(awardNumber, 100);
                }
            }
            else if (!awardType.IsOptionGrant())
            {
                if (awardType.IsCashSettled())
                    ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.CrsuPayoutWithRelease);
                else
                    ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.VestWithRelease);
            }

            if (awardType.IsOptionGrant())
            {
                NewOptionExercisePage.Load().Process(equityHolderCode, awardNumber);
            }
        }
    }
}
