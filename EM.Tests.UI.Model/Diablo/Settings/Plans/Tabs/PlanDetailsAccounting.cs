using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs
{
    public class PlanDetailsAccounting : BaseEmPage<PlanDetailsAccounting>
    {
        private const string PATH = "/em/Settings/Plan/Detail";
        private const string FRAGMENT = "/Accounting";

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.Id)]
        private IWebElement pricingModel;

        [FindsBy(How = How.Id)]
        private IWebElement grantLifeModel;

        [FindsBy(How = How.Id)]
        private IWebElement preAdoptionExpenseAllocation;

        [FindsBy(How = How.Id)]
        private IWebElement postAdoptionExpenseAllocationPerformance;

        [FindsBy(How = How.Id)]
        private IWebElement postAdoptionExpenseAllocationNoPerformance;

        [FindsBy(How = How.Id, Using = "straightLineExpensingMethod")]
        private IWebElement straightLineExpensingMethod;

        [FindsBy(How = How.Id, Using = "planDetail.useDividendsInPricing")]
        private IWebElement useDividendsInPricing;

        [FindsBy(How = How.Id, Using = "planDetail.calculateVolatilityDynamically")]
        private IWebElement calculateVolatilityDynamically;

        [FindsBy(How = How.Id)]
        public IWebElement dynamicVolatilityLookbackYears; // TODO make private

        [FindsBy(How = How.Id, Using = "planDetail.participateInEarnings")]
        private IWebElement participateInEarnings;

        [FindsBy(How = How.Id)]
        private IWebElement optionComputeFvPerformanceAwardsGrant;

        [FindsBy(How = How.Id)]
        private IWebElement optionComputeFvPerformanceAwardsVesting;

        [FindsBy(How = How.Id)]
        private IWebElement optionAmortizeExpenseFromGrant;

        [FindsBy(How = How.Id)]
        private IWebElement optionAmortizeExpenseFromVesting;

        [FindsBy(How = How.Id)]
        private IWebElement optionAccountingMarketPriceFmvGrantDatePrior;

        [FindsBy(How = How.Id)]
        private IWebElement optionAccountingMarketPriceFmvGrantDateCurrent;

        [FindsBy(How = How.Id)]
        private IWebElement optionApplyDefaultRsTaxPaymentMethodGrant;

        [FindsBy(How = How.Id)]
        private IWebElement optionApplyDefaultRsTaxPaymentMethodTax;

#pragma warning restore 649, 169
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly string path;

        public PlanDetailsAccounting(IWebDriver driver)
            : this(driver, null, null) { }

        public PlanDetailsAccounting(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;

            path = (id == null) ? PATH : PATH + "/" + id;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathContains(path);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(pricingModel);
            EnsureSpinnerInactive();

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

        public CheckboxElement CalculateVolatilityDynamically => new CheckboxElement(calculateVolatilityDynamically);
        public CheckboxElement ParticipateInEarnings => new CheckboxElement(participateInEarnings);
        public CheckboxElement UseDividendsInPricing => new CheckboxElement(useDividendsInPricing);

        public void SetPricingModel(PricingModel value)
        {
            new SelectElement(pricingModel).SelectByText(value.GetDescription());
        }

        public void SetGrantLifeModel(GrantLifeModel value)
        {
            new SelectElement(grantLifeModel).SelectByText(value.GetDescription());
        }

        public void SetExpenseAllocationNonPerformance(ExpenseAllocation value)
        {
            new SelectElement(postAdoptionExpenseAllocationNoPerformance).SelectByText(value.GetDescription());
        }

        public void SetExpenseAllocationPerformance(ExpenseAllocation value)
        {
            new SelectElement(postAdoptionExpenseAllocationPerformance).SelectByText(value.GetDescription());
        }

        public void SetStraightLineExpensingMethod(StraightLineExpensingMethod value)
        {
            new SelectElement(straightLineExpensingMethod).SelectByText(value.GetDescription());
        }

        public PlanDetailsAccounting SetGrantDateMarketPriceType(GrantDateMarketPriceType priceType)
        {
            switch (priceType)
            {
                case GrantDateMarketPriceType.PriorDayMarketPrice:
                    new CheckboxElement(optionAccountingMarketPriceFmvGrantDatePrior).Select();
                    break;
                case GrantDateMarketPriceType.GrantDayMarketPrice:
                    new CheckboxElement(optionAccountingMarketPriceFmvGrantDateCurrent).Select();
                    break;
            }
            return this;
        }

        public PlanDetailsAccounting SetApplyDefaultRsTaxPaymentMethod(RSTaxPaymentMethodTiming paymentMethodTiming)
        {
            switch (paymentMethodTiming)
            {
                case RSTaxPaymentMethodTiming.TimeOfGrant:
                    new CheckboxElement(optionApplyDefaultRsTaxPaymentMethodGrant).Select();
                    break;
                case RSTaxPaymentMethodTiming.TimeOfTax:
                    new CheckboxElement(optionApplyDefaultRsTaxPaymentMethodTax).Select();
                    break;
            }
            return this;
        }

        public PlanDetailsAccounting SetComputeFvForPerformanceAwardsAsOf(ExpenseStartType value)
        {
            switch (value)
            {
                case ExpenseStartType.GrantDate:
                    new CheckboxElement(optionComputeFvPerformanceAwardsGrant).Select();
                    break;
                case ExpenseStartType.VestingStartDate:
                    new CheckboxElement(optionComputeFvPerformanceAwardsVesting).Select();
                    break;
            }
            return this;
        }

        public PlanDetailsAccounting SetAmortizeExpenseFrom(ExpenseStartType value)
        {
            switch (value)
            {
                case ExpenseStartType.GrantDate:
                    new CheckboxElement(optionAmortizeExpenseFromGrant).Select();
                    break;
                case ExpenseStartType.VestingStartDate:
                    new CheckboxElement(optionAmortizeExpenseFromVesting).Select();
                    break;
            }
            return this;
        }

        public PlanDetailsAccounting EnterDynamicVolatilityLookbackYears(string value)
        {
            dynamicVolatilityLookbackYears.Set(value);
            return this;
        }

        public PlanDetailsAccounting EnterDynamicVolatilityLookbackYears(decimal value)
        {
            return EnterDynamicVolatilityLookbackYears(value.ToString());
        }
    }
}
