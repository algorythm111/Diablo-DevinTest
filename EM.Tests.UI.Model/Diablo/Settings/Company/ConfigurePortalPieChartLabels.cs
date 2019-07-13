using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class ConfigurePortalPieChartLabels : UiAccordeonSection<ConfigurePortalPieChartLabels>
    {
        public ConfigurePortalPieChartLabels(IWebElement element, ILineWriter output) : base(element, output)
        {
        }
#pragma warning disable 649
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.options_vested_exercisable']")]
        IWebElement optionsVestedExercisable;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.options_unvested_exercisable']")]
        IWebElement optionsUnvestedExercisable;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.options_unvested']")]
        IWebElement optionsUnvested;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.options_exercise_pending']")]
        IWebElement optionsExercisePending;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.awards_unvested']")]
        IWebElement awardsUnvested;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.awards_releaseable']")]
        IWebElement awardsReleaseable;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.awards_deferred_vested']")]
        IWebElement awardsDeferredVested;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.awards_earnable_perf']")]
        IWebElement awardsEarnablePerf;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.options_earnable_perf']")]
        IWebElement optionsEarnablePerf;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.options_perf_exercisable']")]
        IWebElement optionsPerfExercisable;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.shares_owned_rsa']")]
        IWebElement sharesOwnedRsa;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.companySvc.company.participantPortalConfiguration.participantPortalLabels.chart.shares_owned']")]
        IWebElement sharesOwned;
#pragma warning restore 649

        public ConfigurePortalPieChartLabels SetValue(string value)
        {
            optionsVestedExercisable.ClearAndSendKey(value);
            return this;
        }

        public string OptionsVestedExercisable { get { return optionsVestedExercisable.Value(); } set { optionsVestedExercisable.ClearAndSendKey(value); } }
        public string OptionsUnvestedExercisable { get { return optionsUnvestedExercisable.Value(); } set { optionsUnvestedExercisable.ClearAndSendKey(value); } }
        public string OptionsUnvested { get { return optionsUnvested.Value(); } set { optionsUnvested.ClearAndSendKey(value); } }
        public string OptionsExercisePending { get { return optionsExercisePending.Value(); } set { optionsExercisePending.ClearAndSendKey(value); } }
        public string AwardsUnvested { get { return awardsUnvested.Value(); } set { awardsUnvested.ClearAndSendKey(value); } }
        public string AwardsReleaseable { get { return awardsReleaseable.Value(); } set { awardsReleaseable.ClearAndSendKey(value); } }
        public string AwardsDeferredVested { get { return awardsDeferredVested.Value(); } set { awardsDeferredVested.ClearAndSendKey(value); } }
        public string AwardsEarnablePerf { get { return awardsEarnablePerf.Value(); } set { awardsEarnablePerf.ClearAndSendKey(value); } }
        public string OptionsEarnablePerf { get { return optionsEarnablePerf.Value(); } set { optionsEarnablePerf.ClearAndSendKey(value); } }
        public string OptionsPerfExercisable { get { return optionsPerfExercisable.Value(); } set { optionsPerfExercisable.ClearAndSendKey(value); } }
        public string SharesOwnedRsa { get { return sharesOwnedRsa.Value(); } set { sharesOwnedRsa.ClearAndSendKey(value); } }
        public string SharesOwned { get { return sharesOwned.Value(); } set { sharesOwned.ClearAndSendKey(value); } }
    }
}
