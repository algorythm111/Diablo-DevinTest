using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs
{
    public class PlanDetailsGeneral : BaseEmPage<PlanDetailsGeneral>
    {
        private const string PATH = "/em/Settings/Plan/Detail";
        private const string FRAGMENT = "/Profile";

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.Id)]
        private IWebElement planName;

        [FindsBy(How = How.Id)]
        private IWebElement planId;

        [FindsBy(How = How.XPath, Using = "//input[@model='ctrl.planService.planDetail.companyPlanId']")]
        private IWebElement companyPlanId;

        [FindsBy(How = How.Id)]
        private IWebElement securityList;

        [FindsBy(How = How.Id)]
        private IWebElement effectiveOn;

        [FindsBy(How = How.Id)]
        private IWebElement expYears;

        [FindsBy(How = How.XPath, Using = "//*[@id='planDetail.approvedByShareholders']/..")]
        private IWebElement approvedByShareholders;

        [FindsBy(How = How.Id)]
        private IWebElement currentReserveShares;

        [FindsBy(How = How.Id)]
        private IWebElement rsAsOfDate;

        [FindsBy(How = How.Id)]
        private IWebElement reserveShareShares;

        [FindsBy(How = How.Id)]
        private IWebElement reserveShareComment;

        [FindsBy(How = How.Id)]
        private IWebElement addReserveShareButton;

        [FindsBy(How = How.Id)]
        private IWebElement pricingModel;

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='(i,reserveShare) in ctrl.planService.planReserveShares track by $index']")]
        private IList<IWebElement> planReserveShares;

        [FindsBy(How = How.Id)]
        private IWebElement rspAwardType;

        [FindsBy(How = How.Id)]
        private IWebElement rspAsOfDate;

        [FindsBy(How = How.Id)]
        private IWebElement rspReserveFactor;

        [FindsBy(How = How.Id)]
        private IWebElement rspRoundingChoice;

        [FindsBy(How = How.Id)]
        private IWebElement rspApplyMaxPerf;

        [FindsBy(How = How.Id)]
        private IWebElement rspReturnPerfCanc;

        [FindsBy(How = How.Id)]
        private IWebElement addParameterButton;

        #region GrantSettings

        [FindsBy(How = How.Id, Using = "defaultGrantActionSetup")]
        private IWebElement DefaultGrantActionSetup;


        [FindsBy(How = How.Id, Using = "CSARYears")]
        private IWebElement CsarExiresInYear;

        [FindsBy(How = How.Id, Using = "CSARMonths")]
        private IWebElement CsarExiresInMonths;

        [FindsBy(How = How.Id, Using = "CSARDays")]
        private IWebElement CsarExiresInDays;

        [FindsBy(How = How.Id, Using = "ISOYears")]
        private IWebElement IsoExiresInYear;

        [FindsBy(How = How.Id, Using = "ISOMonths")]
        private IWebElement IsoExiresInMonths;

        [FindsBy(How = How.Id, Using = "ISODays")]
        private IWebElement IsoExiresInDays;

        [FindsBy(How = How.Id, Using = "NQSOYears")]
        private IWebElement NqsoExiresInYear;

        [FindsBy(How = How.Id, Using = "NQSOMonths")]
        private IWebElement NqsoExiresInMonths;

        [FindsBy(How = How.Id, Using = "NQSODays")]
        private IWebElement NqsoExiresInDays;

        [FindsBy(How = How.Id, Using = "PNQYears")]
        private IWebElement PnqExiresInYear;

        [FindsBy(How = How.Id, Using = "PNQMonths")]
        private IWebElement PnqExiresInMonths;

        [FindsBy(How = How.Id, Using = "PNQDays")]
        private IWebElement PnqExiresInDays;

        [FindsBy(How = How.Id, Using = "SSARYears")]
        private IWebElement SsarExiresInYear;

        [FindsBy(How = How.Id, Using = "SSARMonths")]
        private IWebElement SsarExiresInMonths;

        [FindsBy(How = How.Id, Using = "SSARDays")]
        private IWebElement SsarExiresInDays;

        #endregion

        #region Grant Namin Box
        [FindsBy(How = How.XPath, Using = "//*[@is-open='ctrl.grantNamingSection.open']")]
        private IWebElement panel;

        [FindsBy(How = How.XPath, Using = "//*[@is-open='ctrl.grantNamingSection.open']//input[not(@disabled)]")]
        private IList<IWebElement> enabledInputs;

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='(i,grantName) in ctrl.planService.planGrantNamingRules track by $index']")]
        private IList<IWebElement> grantNamingRules;

        [FindsBy(How = How.Id, Using = "planPrefix")]
        private IWebElement planPrefix;
        [FindsBy(How = How.Id, Using = "planNumber")]
        private IWebElement planNumber;
        [FindsBy(How = How.Id, Using = "planSuffix")]
        private IWebElement planSuffix;

        [FindsBy(How = How.Id, Using = "NQSOPrefix")]
        private IWebElement NQSOPrefix;
        [FindsBy(How = How.Id, Using = "NQSONumber")]
        private IWebElement NQSONumber;
        [FindsBy(How = How.Id, Using = "NQSOSuffix")]
        private IWebElement NQSOSuffix;

        [FindsBy(How = How.Id, Using = "ISOPrefix")]
        private IWebElement ISOPrefix;
        [FindsBy(How = How.Id, Using = "ISONumber")]
        private IWebElement ISONumber;
        [FindsBy(How = How.Id, Using = "ISOSuffix")]
        private IWebElement ISOSuffix;

        [FindsBy(How = How.Id, Using = "PNQPrefix")]
        private IWebElement PNQPrefix;
        [FindsBy(How = How.Id, Using = "PNQNumber")]
        private IWebElement PNQNumber;
        [FindsBy(How = How.Id, Using = "PNQSuffix")]
        private IWebElement PNQSuffix;

        [FindsBy(How = How.Id, Using = "SSARPrefix")]
        private IWebElement SSARPrefix;
        [FindsBy(How = How.Id, Using = "SSARNumber")]
        private IWebElement SSARNumber;
        [FindsBy(How = How.Id, Using = "SSARSuffix")]
        private IWebElement SSARSuffix;

        [FindsBy(How = How.Id, Using = "CSARPrefix")]
        private IWebElement CSARPrefix;
        [FindsBy(How = How.Id, Using = "CSARNumber")]
        private IWebElement CSARNumber;
        [FindsBy(How = How.Id, Using = "CSARSuffix")]
        private IWebElement CSARSuffix;
        #endregion

#pragma warning restore 649, 169
        #endregion

        public IReadOnlyList<ReservedShareRecord> ReservedShares
        {
            get { return planReserveShares.Select(e => new ReservedShareRecord(e)).ToList().AsReadOnly(); }
        }

        private readonly string id;
        private readonly ILoadableComponent parentPage;
        private readonly string path;
        private bool expectingUrlId;

        public PlanDetailsActions Actions { get; }
        public PlanDetailsTabBar TabBar { get; }

        public PlanDetailsGeneral(IWebDriver driver)
            : this(driver, null, null) { }

        /// <summary>
        /// New Plan page
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="parentPage"></param>
        public PlanDetailsGeneral(IWebDriver driver, ILoadableComponent parentPage)
            : this(driver, null, parentPage) { }

        /// <summary>
        /// Plan Details page
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="id"></param>
        /// <param name="parentPage"></param>
        public PlanDetailsGeneral(IWebDriver driver, string id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.id = id;
            this.parentPage = parentPage;

            Actions = new PlanDetailsActions(driver);
            TabBar = new PlanDetailsTabBar(driver);

            path = (id != null) ? PATH + "/" + id : PATH;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathContains(path);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(planName);

            if (expectingUrlId && !HasUrlId)
            {
                UnableToLoadMessage = "[PlanDetailsGeneral] Missing UrlId";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[PlanDetailsGeneral] Spinner is displayed";
                return false;
            }

            if (!SecurityList.Any())
            {
                UnableToLoadMessage = "[PlanDetailsGeneral] SecurityList.Any()";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        public PlanDetailsGeneral ExpectingUrlId()
        {
            expectingUrlId = true;
            return this;
        }

        #region Fields status
        public bool PlanPrefixEnabled { get { return planPrefix.Enabled; } }
        public bool PlanNumberEnabled { get { return planNumber.Enabled; } }
        public bool PlanSuffixEnabled { get { return planSuffix.Enabled; } }

        public bool NQSOPrefixEnabled { get { return NQSOPrefix.Enabled; } }
        public bool NQSONumberEnabled { get { return NQSONumber.Enabled; } }
        public bool NQSOSuffixEnabled { get { return NQSOSuffix.Enabled; } }

        public bool ISOPrefixEnabled { get { return ISOPrefix.Enabled; } }
        public bool ISONumberEnabled { get { return ISONumber.Enabled; } }
        public bool ISOSuffixEnabled { get { return ISOSuffix.Enabled; } }

        public bool PNQPrefixEnabled { get { return PNQPrefix.Enabled; } }
        public bool PNQNumberEnabled { get { return PNQNumber.Enabled; } }
        public bool PNQSuffixEnabled { get { return PNQSuffix.Enabled; } }

        public bool SSARPrefixEnabled { get { return SSARPrefix.Enabled; } }
        public bool SSARNumberEnabled { get { return SSARNumber.Enabled; } }
        public bool SSARSuffixEnabled { get { return SSARSuffix.Enabled; } }

        public bool CSARPrefixEnabled { get { return CSARPrefix.Enabled; } }
        public bool CSARNumberEnabled { get { return CSARNumber.Enabled; } }
        public bool CSARSuffixEnabled { get { return CSARSuffix.Enabled; } }

        #endregion

        #region Getters
        public string PlanId { get { return planId.Value(); } }

        public bool ApprovedByShareholdersSelected()
        {
            return new CheckboxElement(approvedByShareholders).Selected;
        }

        public string CurrentReserveShares
        {
            get { return currentReserveShares.Value(); }
        }

        public decimal CurrentReserveSharesAsDecimal
        {
            get { return decimal.Parse(CurrentReserveShares, System.Globalization.NumberStyles.AllowThousands | System.Globalization.NumberStyles.AllowDecimalPoint); }
        }

        public string ExpiresInYears
        {
            get { return expYears.Value(); }
        }

        #region Grant Naming Box
        public string PlanPrefixValue { get { return planPrefix.GetAttribute("value"); } }
        public string PlanNumberValue { get { return planNumber.GetAttribute("value"); } }
        public string PlanSuffixValue { get { return planSuffix.GetAttribute("value"); } }

        public string NQSOPrefixValue { get { return NQSOPrefix.GetAttribute("value"); } }
        public string NQSONumberValue { get { return NQSONumber.GetAttribute("value"); } }
        public string NQSOSuffixValue { get { return NQSOSuffix.GetAttribute("value"); } }

        public string ISOPrefixValue { get { return ISOPrefix.GetAttribute("value"); } }
        public string ISONumberValue { get { return ISONumber.GetAttribute("value"); } }
        public string ISOSuffixValue { get { return ISOSuffix.GetAttribute("value"); } }

        public string PNQPrefixValue { get { return PNQPrefix.GetAttribute("value"); } }
        public string PNQNumberValue { get { return PNQNumber.GetAttribute("value"); } }
        public string PNQSuffixValue { get { return PNQSuffix.GetAttribute("value"); } }

        public string SSARPrefixValue { get { return SSARPrefix.GetAttribute("value"); } }
        public string SSARNumberValue { get { return SSARNumber.GetAttribute("value"); } }
        public string SSARSuffixValue { get { return SSARSuffix.GetAttribute("value"); } }

        public string CSARPrefixValue { get { return CSARPrefix.GetAttribute("value"); } }
        public string CSARNumberValue { get { return CSARNumber.GetAttribute("value"); } }
        public string CSARSuffixValue { get { return CSARSuffix.GetAttribute("value"); } }
        #endregion

        #endregion

        #region Setters

        public PlanDetailsGeneral EnterPlanName(string value)
        {
            planName.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterExpiresInYears(string value)
        {
            expYears.Set(value);
            return this;
        }

        public PlanDetailsGeneral SelectSecurity(string security)
        {
            securityList.Set(security);
            return this;
        }

        public CheckboxElement ApprovedByShareholders => new CheckboxElement(approvedByShareholders);
        public IReadOnlyList<string> SecurityList => securityList.Values();

        public string EffectiveOn => effectiveOn.Value();

        public DateTime EffectiveOnAsDateTime => DiabloHelper.ParseDate(EffectiveOn);

        public PlanDetailsGeneral EnterEffectiveOn(string value)
        {
            effectiveOn.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterEffectiveOn(DateTime value)
        {
            return EnterEffectiveOn(DiabloHelper.Date(value));
        }

        private PlanDetailsGeneral EnterEffectiveOn(object date)
        {
            throw new NotImplementedException();
        }

        #region Grant naming Box
        // Enter plan
        public PlanDetailsGeneral EnterPlanPrefix(string value)
        {
            planPrefix.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterPlanNumber(string value)
        {
            planNumber.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterPlanSuffix(string value)
        {
            planSuffix.Set(value);
            return this;
        }

        // Enter CSAR
        public PlanDetailsGeneral EnterCsarPrefix(string value)
        {
            CSARPrefix.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterCsarNumber(string value)
        {
            CSARNumber.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterCsarSuffix(string value)
        {
            CSARSuffix.Set(value);
            return this;
        }

        // Enter ISO
        public PlanDetailsGeneral EnterIsoPrefix(string value)
        {
            ISOPrefix.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterIsoNumber(string value)
        {
            ISONumber.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterIsoSuffix(string value)
        {
            ISOSuffix.Set(value);
            return this;
        }

        // Enter NQSO
        public PlanDetailsGeneral EnterNqsoPrefix(string value)
        {
            NQSOPrefix.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterNqsoNumber(string value)
        {
            NQSONumber.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterNqsoSuffix(string value)
        {
            NQSOSuffix.Set(value);
            return this;
        }

        // Enter PNQ
        public PlanDetailsGeneral EnterPnqPrefix(string value)
        {
            PNQPrefix.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterPnqNumber(string value)
        {
            PNQNumber.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterPnqSuffix(string value)
        {
            PNQSuffix.Set(value);
            return this;
        }

        // Enter SSAR
        public PlanDetailsGeneral EnterSsarPrefix(string value)
        {
            SSARPrefix.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterSsarNumber(string value)
        {
            SSARNumber.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterSsarSuffix(string value)
        {
            SSARSuffix.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterNaming(string grantType, string prefix, string number, string suffix)
        {
            switch (grantType)
            {
                case "CSAR":
                    EnterCsarPrefix(prefix);
                    //EnterCsarNumber(number);
                    EnterCsarSuffix(suffix);
                    break;
                case "ISO":
                    EnterIsoPrefix(prefix);
                    //EnterIsoNumber(number);
                    EnterIsoSuffix(suffix);
                    break;
                case "NQSO":
                    EnterNqsoPrefix(prefix);
                    //EnterNqsoNumber(number);
                    EnterNqsoSuffix(suffix);
                    break;
                case "PNQ":
                    EnterPnqPrefix(prefix);
                    //EnterPnqNumber(number);
                    EnterPnqSuffix(suffix);
                    break;
                case "SSAR":
                    EnterSsarPrefix(prefix);
                    //EnterSsarNumber(number);
                    EnterSsarSuffix(suffix);
                    break;
                default:
                    throw new InvalidOperationException();
            }

            return this;
        }
        #endregion

        #endregion

        #region Reserve Shares

        public PlanDetailsGeneral EnterReserveShareAsOfDate(string value)
        {
            rsAsOfDate.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterReserveShareAsOfDate(DateTime value)
        {
            return EnterReserveShareAsOfDate(DiabloHelper.Date(value));
        }

        public PlanDetailsGeneral EnterReserveShareShares(string value)
        {
            reserveShareShares.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterReserveShareShares(decimal value)
        {
            return EnterReserveShareShares(value.ToString());
        }

        public PlanDetailsGeneral EnterReserveShareComment(string value)
        {
            reserveShareComment.Set(value);
            return this;
        }

        public PlanDetailsGeneral ClickAddReserveShareButton()
        {
            addReserveShareButton.ScrollToCenter().Click();
            return this;
        }

        public PlanDetailsGeneral AddReserveShares(DateTime date, decimal shares, string comment = null)
        {
            EnterReserveShareAsOfDate(date);
            EnterReserveShareShares(shares);
            if (comment != null) EnterReserveShareComment(comment);
            return ClickAddReserveShareButton();
        }

        public bool AddReserveShareButtonEnabled => addReserveShareButton.IsEnabled();

        #endregion

        // Reserved Shares Parameter
        public PlanDetailsGeneral SelectReservedShareParameterType(string value)
        {
            rspAwardType.Set(value);
            return this;
        }

        public PlanDetailsGeneral SelectReservedShareParameterType(AwardType value)
        {
            if (value == AwardType.PSUM || value == AwardType.PSUB) value = AwardType.PSU;
            else if (value == AwardType.PSSM || value == AwardType.PSSB) value = AwardType.PSS;
            else if (value == AwardType.CPSUM || value == AwardType.CPSUB) value = AwardType.CPSU;
            return SelectReservedShareParameterType(value.GetDescription());
        }

        public PlanDetailsGeneral EnterReservedShareParameterAsOfDate(string value)
        {
            rspAsOfDate.Set(value);
            return this;
        }
        public PlanDetailsGeneral EnterReservedShareParameterAsOfDate(DateTime value)
        {
            return EnterReservedShareParameterAsOfDate(DiabloHelper.Date(value));
        }

        public PlanDetailsGeneral EnterReservedShareParameterFactor(string value)
        {
            rspReserveFactor.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterReservedShareParameterFactor(decimal value)
        {
            return EnterReservedShareParameterFactor(value.ToString());
        }

        public PlanDetailsGeneral SelectReservedShareParameterRoundingRule(string value)
        {
            rspRoundingChoice.Set(value);
            return this;
        }

        public PlanDetailsGeneral SelectReservedShareParameterRoundingRule(RoundingRule value)
        {
            return SelectReservedShareParameterRoundingRule(value.GetDescription());
        }

        public PlanDetailsGeneral SetReservedShareParameterApplyMaximumPerformanceFactor(bool value)
        {
            new CheckboxElement(rspApplyMaxPerf).SetSelect(value);
            return this;
        }

        public PlanDetailsGeneral SetReservedShareParameterReturnPerformanceCancellations(bool value)
        {
            new CheckboxElement(rspReturnPerfCanc).SetSelect(value);
            return this;
        }

        private void ClickAddParameterButton()
        {
            addParameterButton.Click();
        }

        public PlanDetailsGeneral AddParameter()
        {
            ClickAddParameterButton();
            return this;
        }

        public PlanDetailsGeneral AddParameter(AwardType awardType, DateTime date, decimal reserveFactor, RoundingRule rounding)
        {
            SelectReservedShareParameterType(awardType);
            EnterReservedShareParameterAsOfDate(date);
            EnterReservedShareParameterFactor(reserveFactor);
            SelectReservedShareParameterRoundingRule(rounding);
            return AddParameter();
        }

        #region Grant Settings

        public PlanDetailsGeneral EnterCsarExpiresInYears(string value)
        {
            CsarExiresInYear.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterCsarExiresInMonths(string value)
        {
            CsarExiresInMonths.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterCsarExpiresInDays(string value)
        {
            CsarExiresInDays.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterIsoExpiresInYears(string value)
        {
            IsoExiresInYear.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterIsoExiresInMonths(string value)
        {
            IsoExiresInMonths.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterIsoExpiresInDays(string value)
        {
            IsoExiresInDays.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterNqsoExpiresInYears(string value)
        {
            NqsoExiresInYear.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterNqsoExiresInMonths(string value)
        {
            NqsoExiresInMonths.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterNqsoExpiresInDays(string value)
        {
            NqsoExiresInDays.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterPnqExpiresInYears(string value)
        {
            PnqExiresInYear.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterPnqExiresInMonths(string value)
        {
            PnqExiresInMonths.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterPnqExpiresInDays(string value)
        {
            PnqExiresInDays.Set(value);
            return this;
        }


        public PlanDetailsGeneral EnterSsarExpiresInYears(string value)
        {
            SsarExiresInYear.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterSsarExiresInMonths(string value)
        {
            SsarExiresInMonths.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterSsarExpiresInDays(string value)
        {
            SsarExiresInDays.Set(value);
            return this;
        }

        public PlanDetailsGeneral EnterCsarExpiresIn(string years, string months, string days)
        {
            EnterCsarExpiresInYears(years);
            EnterCsarExiresInMonths(months);
            EnterCsarExpiresInDays(days);
            return this;
        }

        public PlanDetailsGeneral EnterIsoExpiresIn(string years, string months, string days)
        {
            EnterIsoExpiresInYears(years);
            EnterIsoExiresInMonths(months);
            EnterIsoExpiresInDays(days);
            return this;
        }

        public PlanDetailsGeneral EnterNqsoExpiresIn(string years, string months, string days)
        {
            EnterNqsoExpiresInYears(years);
            EnterNqsoExiresInMonths(months);
            EnterNqsoExpiresInDays(days);
            return this;
        }

        public PlanDetailsGeneral EnterPnqExpiresIn(string years, string months, string days)
        {
            EnterPnqExpiresInYears(years);
            EnterPnqExiresInMonths(months);
            EnterPnqExpiresInDays(days);
            return this;
        }

        public PlanDetailsGeneral EnterSsarExpiresIn(string years, string months, string days)
        {
            EnterSsarExpiresInYears(years);
            EnterSsarExiresInMonths(months);
            EnterSsarExpiresInDays(days);
            return this;
        }

        public PlanDetailsGeneral EnterExpiresIn(AwardType grantType, int years, int months, int days)
        {
            string y = years.ToString();
            string m = months.ToString();
            string d = days.ToString();

            switch (grantType)
            {
                case AwardType.CSAR: return EnterCsarExpiresIn(y, m, d);
                case AwardType.ISO: return EnterIsoExpiresIn(y, m, d);
                case AwardType.NQSO: return EnterNqsoExpiresIn(y, m, d);
                case AwardType.PNQ: return EnterPnqExpiresIn(y, m, d);
                case AwardType.SSAR: return EnterSsarExpiresIn(y, m, d);
                default: throw new ArgumentException();
            }
        }

        #endregion

        #region Grant Naming Box Methods

        public PlanDetailsGeneral ClearGrantNamingBox()
        {
            foreach (var input in enabledInputs) input.Clear();
            foreach (var input in enabledInputs) input.Clear();
            return this;
        }

        public IList<GrantNamingRule> GrantNamingRules => grantNamingRules.Select(e => new GrantNamingRule(e)).ToList().AsReadOnly();

        #endregion

        #region Convenience Methods

        public PlanDetailsGeneral FillMandatoryFields(string planName, string security, DateTime effectiveDate, int expiresInYears, int planNumber)
        {
            EnterPlanName(planName);
            SelectSecurity(security);
            EnterEffectiveOn(EffectiveOn);
            EnterExpiresInYears(expiresInYears.ToString());
            EnterPlanNumber(planNumber.ToString());
            return this;
        }

        #endregion

        public class ReservedShareRecord : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "[ng-model='vm.dateModel']")]
            private IWebElement asOfDate;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.planService.planReserveShares[i].shares']")]
            private IWebElement shares;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.planService.planReserveShares[i].comment']")]
            private IWebElement comment;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteReserveShare($index)']")]
            private IWebElement deleteButton;

#pragma warning restore 649
            #endregion

            private readonly IWebElement container;

            public ReservedShareRecord(IWebElement container)
                : base(container)
            {
                this.container = container;
            }

            public string AsOfDate => asOfDate.Value();
            public DateTime AsOfDateAsDateTime => DiabloHelper.ParseDate(AsOfDate);
            public string Shares => shares.Value();
            public decimal SharesAsDecimal => decimal.Parse(Shares, NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);
            public string Comment => comment.Value();

            public ReservedShareRecord Delete()
            {
                deleteButton.Click();
                return this;
            }
        }

        public class GrantNamingRule : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.TagName, Using = "label")]
            private IWebElement label;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.planService.planGrantNamingRules[i].prefix']")]
            private IWebElement prefix;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.planService.planGrantNamingRules[i].nextNumber']")]
            private IWebElement number;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.planService.planGrantNamingRules[i].suffix']")]
            private IWebElement suffix;

#pragma warning restore 649
            #endregion

            private readonly IWebElement container;

            public string Label => label.Value();
            public AwardType AwardType => Label.GetValueFromDescription<AwardType>();
            public string Prefix => prefix.Value();
            public string Number => number.Value();
            public string Suffix => suffix.Value();

            public GrantNamingRule(IWebElement container) : base(container)
            {
                this.container = container;
            }

            public GrantNamingRule EnterPrefix(string value)
            {
                prefix.Set(value);
                return this;
            }

            public GrantNamingRule EnterNumber(string value)
            {
                number.Set(value);
                return this;
            }

            public GrantNamingRule EnterSuffix(string value)
            {
                suffix.Set(value);
                return this;
            }
        }
    }
}
