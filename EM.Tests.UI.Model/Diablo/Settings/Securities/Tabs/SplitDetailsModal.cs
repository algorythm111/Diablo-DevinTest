using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class SplitDetailsModal : Modal<SplitDetailsModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Name)]
        IWebElement recordSplitDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.split.conversionFactorPostSplit']")]
        IWebElement conversionFactorPostSplit;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.split.conversionFactorPreSplit']")]
        IWebElement conversionFactorPreSplit;

        [FindsBy(How = How.Name)]
        IWebElement declarationDate;

        [FindsBy(How = How.Name)]
        IWebElement payableDate;

        [FindsBy(How = How.Name)]
        IWebElement exDate;

        [FindsBy(How = How.Id)]
        IWebElement fractionalShareRoundingDown;

        [FindsBy(How = How.Id)]
        IWebElement fractionalShareRoundingStandard54;

        [FindsBy(How = How.Id)]
        IWebElement fractionalShareRoundingUp;

        [FindsBy(How = How.Id)]
        IWebElement stockPriceRoundingDown;

        [FindsBy(How = How.Id)]
        IWebElement stockPriceRoundingStandard54;

        [FindsBy(How = How.Id)]
        IWebElement stockPriceRoundingUp;

        // select
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.split.priceRoundingPrecision']")]
        IWebElement priceRoundingPrecision;

        // checkbox
        [FindsBy(How = How.XPath, Using = "//*[@id='approvedForProcessing']/..")]
        IWebElement approvedForProcessing;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveAndClose()']")]
        IWebElement saveAndCloseButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-value^='ctrl.split.processingBeginDate']")]
        IWebElement processingBeginDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-value^='ctrl.split.processingEndDate']")]
        IWebElement processingEndDate;

#pragma warning restore 649
        #endregion

        public SplitDetailsModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[SplitDetails] spinner is displayed";
                return false;
            }

            if (!recordSplitDate.Displayed)
            {
                UnableToLoadMessage = "[SplitDetails] recordSplitDate is now displayed";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        public string RecordSplitDate => recordSplitDate.Value();
        public DateTime RecordSplitDateAsDateTime => DiabloHelper.ParseDate(RecordSplitDate);
        public string ConversionFactorPostSplit => conversionFactorPostSplit.Value();
        public decimal ConversionFactorPostSplitAsDecimal => decimal.Parse(ConversionFactorPostSplit);
        public string ConversionFactorPreSplit => conversionFactorPreSplit.Value();
        public decimal ConversionFactorPreSplitAsDecimal => decimal.Parse(ConversionFactorPreSplit);
        public bool FractionalShareRoundingDownSelected => fractionalShareRoundingDown.Selected;
        public bool FractionalShareRoundingUpSelected => fractionalShareRoundingUp.Selected;
        public bool FractionalShareRoundingStandard54Selected => fractionalShareRoundingStandard54.Selected;
        public RoundingRule FractionalSharesRoundingRule
        {
            get
            {
                if (FractionalShareRoundingDownSelected) return RoundingRule.Down;
                if (FractionalShareRoundingUpSelected) return RoundingRule.Up;
                if (FractionalShareRoundingStandard54Selected) return RoundingRule.Standard54;
                throw new InvalidOperationException();
            }
        }
        public bool StockPriceRoundingRuleDownSelected => stockPriceRoundingDown.Selected;
        public bool StockPriceRoundingRuleUpSelected => stockPriceRoundingUp.Selected;
        public bool StockPriceRoundingRuleStandard54Selected => stockPriceRoundingStandard54.Selected;
        public RoundingRule StockPriceRoundingRule
        {
            get
            {
                if (StockPriceRoundingRuleDownSelected) return RoundingRule.Down;
                if (StockPriceRoundingRuleUpSelected) return RoundingRule.Up;
                if (StockPriceRoundingRuleStandard54Selected) return RoundingRule.Standard54;
                throw new InvalidOperationException();
            }
        }
        public string PriceRoundingPrecision => priceRoundingPrecision.Value();
        public int PriceRoundingPrecisionAsInt => int.Parse(PriceRoundingPrecision);
        public string DeclarationDate => declarationDate.Value();
        public DateTime DeclarationDateAsDateTime => DiabloHelper.ParseDate(DeclarationDate);
        public string PayableDate => payableDate.Value();
        public DateTime PayableDateAsDateTime => DiabloHelper.ParseDate(PayableDate);
        public string ExDate => exDate.Value();
        public DateTime ExDateAsDateTime => DiabloHelper.ParseDate(ExDate);
        public bool ApprovedForProcessing => new CheckboxElement(approvedForProcessing).Selected;
        public string ProcessingBeginDate => processingBeginDate.Value();
        public string ProcessingEndDate => processingEndDate.Value();

        public SecurityDetailSplits Cancel()
        {
            ClickCancel();
            return new SecurityDetailSplits(driver).Load();
        }

        public SecurityDetailSplits SaveAndClose()
        {
            saveAndCloseButton.Click();
            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(30));
            WaitForClose();
            return new SecurityDetailSplits(driver).Load();
        }

        public SplitDetailsModal SelectFractionalSharesRoundingRule(RoundingRule value)
        {
            switch (value)
            {
                case RoundingRule.Down: return SelectFractionalSharesRoundingDown();
                case RoundingRule.Standard54: return SelectFractionalSharesRoundingStandard54();
                case RoundingRule.Up: return SelectFractionalSharesRoundingUp();
                default: throw new InvalidOperationException();
            }
        }

        public SplitDetailsModal SelectStockPriceRoundingRule(RoundingRule value)
        {
            switch (value)
            {
                case RoundingRule.Down: return SelectStockPriceRoundingDown();
                case RoundingRule.Standard54: return SelectStockPriceRoundingStandard54();
                case RoundingRule.Up: return SelectStockPriceRoundingUp();
                default: throw new InvalidOperationException();
            }
        }

        // TODO add methods
        public SplitDetailsModal SetPriceRoundingPrecision(string value)
        {
            priceRoundingPrecision.Set(value);
            return this;
        }
        public SplitDetailsModal SetPriceRoundingPrecision(int value)
        {
            return SetPriceRoundingPrecision(value.ToString());
        }

        public SplitDetailsModal SetExDate(string value)
        {
            exDate.Set(value);
            return this;
        }

        public SplitDetailsModal SetExDate(DateTime value)
        {
            return SetExDate(DiabloHelper.Date(value));
        }

        public SplitDetailsModal SetPayableDate(string value)
        {
            payableDate.Set(value);
            return this;
        }

        public SplitDetailsModal SetPayableDate(DateTime value)
        {
            return SetPayableDate(DiabloHelper.Date(value));
        }

        public SplitDetailsModal SetDeclarationDate(string value)
        {
            declarationDate.Set(value);
            return this;
        }

        public SplitDetailsModal SetDeclarationDate(DateTime value)
        {
            return SetDeclarationDate(DiabloHelper.Date(value));
        }

        public SplitDetailsModal SetRecordSplitDate(string value)
        {
            recordSplitDate.Set(value);
            return this;
        }

        public SplitDetailsModal SetRecordSplitDate(DateTime value)
        {
            return SetRecordSplitDate(DiabloHelper.Date(value));
        }

        public SplitDetailsModal SetConversionFactorPostSplit(string value)
        {
            conversionFactorPostSplit.Set(value);
            return this;
        }

        public SplitDetailsModal SetConversionFactorPostSplit(decimal value)
        {
            return SetConversionFactorPostSplit(value.ToString());
        }

        public SplitDetailsModal SetConversionFactorPreSplit(string value)
        {
            conversionFactorPreSplit.Set(value);
            return this;
        }

        public SplitDetailsModal SetConversionFactorPreSplit(decimal value)
        {
            return SetConversionFactorPreSplit(value.ToString());
        }

        public SplitDetailsModal SelectFractionalSharesRoundingDown()
        {
            fractionalShareRoundingDown.Click();
            return this;
        }

        public SplitDetailsModal SelectFractionalSharesRoundingStandard54()
        {
            fractionalShareRoundingStandard54.Click();
            return this;
        }

        public SplitDetailsModal SelectFractionalSharesRoundingUp()
        {
            fractionalShareRoundingUp.Click();
            return this;
        }

        public SplitDetailsModal SelectStockPriceRoundingDown()
        {
            stockPriceRoundingDown.Click();
            return this;
        }

        public SplitDetailsModal SelectStockPriceRoundingStandard54()
        {
            stockPriceRoundingStandard54.Click();
            return this;
        }

        public SplitDetailsModal SelectStockPriceRoundingUp()
        {
            stockPriceRoundingUp.Click();
            return this;
        }

        public SplitDetailsModal SelectApprovedForProcessing()
        {
            new CheckboxElement(approvedForProcessing).Select();
            return this;
        }
    }
}
