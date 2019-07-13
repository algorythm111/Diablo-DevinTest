using EM.BusinessLogic.Plans.Enums;
using EM.DTO.Securities;
using EM.Tests.UI.Model.Components;
using EM.Utilities.Extensions;
using FluentValidation;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class SecurityDetailsSplits : SlowLoadableComponentEx<SecurityDetailsSplits>
    {
        private string PATH(string secId) => $"/em/Settings/Securities/Detail{secId}";
        private const string FRAGMENT = "/Splits";

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.requestNewSplit()']")]
        protected IWebElement requestNew;

        // List items
        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'securityDetail.stockSplits')]")]
        protected IList<IWebElement> Entries;

        private string id;
        private ILoadableComponent parentPage;

        /// <summary>
        /// Security Details / Splits tab
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="output"></param>
        /// <param name="id"></param>
        /// <param name="parentPage"></param>
        public SecurityDetailsSplits(IWebDriver driver, ILineWriter output, string id, ILoadableComponent parentPage)
            : base(driver, output, TimeSpan.FromSeconds(10))
        {
            this.id = id;
            this.parentPage = parentPage;
            PageFactory.InitElements(driver, this);
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && PATH(Nuller(id)) != null)
            {
                parentPage.Load();
                driver.Open(PATH(Nuller(id)));
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.CurrentPathMatches(PATH(Nuller(id))))
            {
                UnableToLoadMessage = "invalid path";
                output.WriteLine(UnableToLoadMessage);
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "invalid fragment";
                output.WriteLine(UnableToLoadMessage);
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "spinner is displayed";
                output.WriteLine(UnableToLoadMessage);
                return false;
            }
            return true;
        }

        string Nuller(string value)
        {
            if (value == null)
                return value;
            return "/" + value;
        }

        public bool RequestNewButtonDisplayed => requestNew.IsDisplayed();

        public SplitDetailsModal ClickRequestNew()
        {
            requestNew.Click();
            return new SplitDetailsModal(driver, output).Load();
        }

        public IReadOnlyList<Item> Items => Entries.Select(e => new Item(e, driver, output)).ToList().AsReadOnly();

        public class Item
        {
#pragma warning disable 649
            [FindsBy(How = How.Name, Using = "authorizationDate")]
            IWebElement authorizationDate;
            [FindsBy(How = How.CssSelector, Using = "[ng-model='split.conversionFactorPostSplit']")]
            IWebElement postSplit;
            [FindsBy(How = How.CssSelector, Using = "[ng-model='split.conversionFactorPreSplit']")]
            IWebElement preSplit;
            [FindsBy(How = How.CssSelector, Using = "[ng-model='split.splitType']")]
            IWebElement splitType;
            [FindsBy(How = How.CssSelector, Using = "[ng-model='split.approvedForProcessing']")]
            IWebElement approvedForProcessingCheckbox;
            [FindsBy(How = How.XPath, Using = "//label[contains(@for, 'approvedForProcessing')]")]
            IWebElement approvedForProcessingLabel;
            [FindsBy(How = How.CssSelector, Using = "[ng-model=split.processingBeginDate']")]
            IWebElement processingBeginDate;
            [FindsBy(How = How.CssSelector, Using = "[ng-model=split.processingEndDate']")]
            IWebElement processingEndDate;
            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.editSplit(split)']")]
            IWebElement edit;
            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteSplit($index)']")]
            IWebElement delete;
#pragma warning restore 649

            IWebDriver driver;
            IWebElement container;
            ILineWriter output;

            public Item(IWebElement container, IWebDriver driver, ILineWriter output)
            {
                PageFactory.InitElements(container, this);
                this.container = container;
                this.driver = driver;
                this.output = output;
            }

            public string RecordDateValue => authorizationDate.Value();
            public string PostSplitValue => postSplit.Value();
            public string PreSplitValue => preSplit.Value();
            public string SplitTypeValue => splitType.Value();
            public bool IsApprovedForProcessingSelected => approvedForProcessingCheckbox.Selected;
            public string ProcessingStartValue => processingBeginDate.Value();
            public string ProcessingEndValue => processingEndDate.Value();

            public Item EnterDate(string value)
            {
                authorizationDate.ClearAndSendKey(value);
                return this;
            }

            public Item EnterPostPlit(string value)
            {
                postSplit.ClearAndSendKey(value);
                return this;
            }

            public Item EnterPreSplit(string value)
            {
                preSplit.ClearAndSendKey(value);
                return this;
            }

            private void SetApprovedForProcessingSelected(bool selected)
            {
                if (IsApprovedForProcessingSelected != selected)
                {
                    approvedForProcessingLabel.Click();
                }
            }

            public Item SelectApprovedForProcessing()
            {
                SetApprovedForProcessingSelected(true);
                return this;
            }

            public Item DeselectApprovedForProcessing()
            {
                SetApprovedForProcessingSelected(false);
                return this;
            }

            public SplitDetailsModal ClickEdit()
            {
                edit.Click();
                return new SplitDetailsModal(driver, output).Load();
            }

            public void ClickDelete()
            {
                delete.Click();
            }
        }
    }

    public class SplitsTabValidator : AbstractValidator<SecurityDetailsSplits>
    {
        public SplitsTabValidator(SecurityDTO dto)
        {
            var split = dto.StockSplits.FirstOrDefault();
            if (split != null)
            {
                RuleFor(x => x.Items.First().RecordDateValue).Equal(DiabloHelper.Date(split.SplitRecordDate));
                RuleFor(x => x.Items.First().PostSplitValue).Equal(split.ConversionFactorPostSplit.ToString(CultureInfo.InvariantCulture));
                RuleFor(x => x.Items.First().PreSplitValue).Equal(split.ConversionFactorPreSplit.ToString(CultureInfo.InvariantCulture));
            }
        }
    }

    public static class SplitsDataProcessor
    {
        public static void GenerateData(SecurityDTO dto, SplitDetailsModal splitDetails)
        {
            var split = dto.StockSplits.FirstOrDefault();
            if (split != null)
            {
                splitDetails.SetRecordSplitDate(split.SplitRecordDate);
                splitDetails.SetConversionFactorPostSplit(split.ConversionFactorPostSplit.ToString(CultureInfo.InvariantCulture));
                splitDetails.SetConversionFactorPreSplit(split.ConversionFactorPreSplit.ToString(CultureInfo.InvariantCulture));

                splitDetails.SelectFractionalSharesRoundingDown(split.FractionalShareRounding.Equals("Down"));
                splitDetails.SelectFractionalSharesRoundingStandard54(split.FractionalShareRounding.Equals(RoundingRule.Standard54.GetDescription()));
                splitDetails.SelectFractionalSharesRoundingUp(split.FractionalShareRounding.Equals("Up"));

                splitDetails.SelectStockPriceRoundingDown(split.StockPriceRounding.Equals("Down"));
                splitDetails.SelectStockPriceRoundingDown(split.StockPriceRounding.Equals(RoundingRule.Standard54.GetDescription()));
                splitDetails.SelectStockPriceRoundingDown(split.StockPriceRounding.Equals("Up"));

                splitDetails.SetPriceRoundingPrecision(split.PriceRoundingPrecision.ToString());

                splitDetails.SetDeclarationDate(split.DeclarationDate);
                splitDetails.SetPayableDate(split.PayableDate);
                splitDetails.SetExDate(split.ExDate);
            }
            splitDetails.SuccesssfullSaveAndClose();
        }

        public static void UpdateData(SecurityDTO dto, SplitDetailsModal splitEditModal)
        {
            var split = dto.StockSplits.FirstOrDefault();
            if (split != null)
            {
                splitEditModal.SetRecordSplitDate(split.SplitRecordDate);
                splitEditModal.SetConversionFactorPostSplit(split.ConversionFactorPostSplit.ToString(CultureInfo.InvariantCulture));
                splitEditModal.SetConversionFactorPreSplit(split.ConversionFactorPreSplit.ToString(CultureInfo.InvariantCulture));
                splitEditModal.SelectFractionalSharesRoundingDown(split.FractionalShareRounding.Equals("Down"));
                splitEditModal.SelectFractionalSharesRoundingStandard54(split.FractionalShareRounding.Equals(RoundingRule.Standard54.GetDescription()));
                splitEditModal.SelectFractionalSharesRoundingUp(split.FractionalShareRounding.Equals("Up"));

                splitEditModal.SelectStockPriceRoundingDown(split.StockPriceRounding.Equals("Down"));
                splitEditModal.SelectStockPriceRoundingStandard54(split.StockPriceRounding.Equals(RoundingRule.Standard54.GetDescription()));
                splitEditModal.SelectStockPriceRoundingUp(split.StockPriceRounding.Equals("Up"));
                splitEditModal.SetPriceRoundingPrecision(split.PriceRoundingPrecision.ToString());

                splitEditModal.SetDeclarationDate(split.DeclarationDate);
                splitEditModal.SetPayableDate(split.PayableDate);
                splitEditModal.SetExDate(split.ExDate);
            }
            splitEditModal.SaveAndClose();
        }
    }
}
