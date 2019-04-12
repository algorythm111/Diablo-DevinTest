using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.EsppDispositions
{
    public class EsppDispositionsDetail : BaseEmPage<EsppDispositionsDetail>
    {
        private const string PATH_START = "/em/Administration/EsppDispositions/Detail/";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id, Using = "admin.esppDispositions")]
        private IWebElement esppDispositions;

        // Select Participant
        [FindsBy(How = How.Id)]
        private IWebElement participants;

        // Disposition Information

        [FindsBy(How = How.Id)]
        private IWebElement participantId;

        [FindsBy(How = How.Id)]
        private IWebElement participantName;

        [FindsBy(How = How.Id)]
        private IWebElement dispSequenceNo;


        [FindsBy(How = How.Id)]
        private IWebElement dispositionNumber;

        [FindsBy(How = How.Id)]
        private IWebElement dispositionType;

        [FindsBy(How = How.Id)]
        private IWebElement dispositionDate;

        [FindsBy(How = How.Id)]
        private IWebElement shares;

        [FindsBy(How = How.Id)]
        private IWebElement dispositionPrice;

        // Transaction Details
        [FindsBy(How = How.Id)]
        private IWebElement brokerFee;

        [FindsBy(How = How.Id)]
        private IWebElement commission;

        [FindsBy(How = How.Id)]
        private IWebElement secFee;

        [FindsBy(How = How.Id)]
        private IWebElement shippingFee;

        [FindsBy(How = How.Id)]
        private IWebElement transactionFee;

        [FindsBy(How = How.Id)]
        private IWebElement totalFees;

        [FindsBy(How = How.Id)]
        private IWebElement feesPaid;

        // Lots
        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='purchaseLot in ctrl.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots']")]
        private IList<IWebElement> dispositionPurchaseLots;

#pragma warning restore 649
        #endregion

        public EsppDispositionsDetailActions Actions { get; }

        private readonly ILoadableComponent parentPage;
        private readonly string path;
        private readonly int? id;

        public EsppDispositionsDetail(IWebDriver driver) : this(driver, null, null) { }

        public EsppDispositionsDetail(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            this.id = id;
            this.path = id >= 0 ? PATH_START + "/" + id : id != null ? PATH_START : null;
            Actions = new EsppDispositionsDetailActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (path != null) PathEqual(path);
            else PathContains(PATH_START);
            ElementDisplayed(esppDispositions);
            EnsureSpinnerInactive();
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && id != null)
            {
                parentPage.Load();
                driver.Open(path);
            }
        }

        public Typeahead Participants => new Typeahead(participants);

        public EsppDispositionsDetail EnterParticipant(string value)
        {
            Participants.Set(value);
            return new EsppDispositionsDetail(driver).Load();
        }

        // Disposition Information
        public string ParticipantId => participantId.Value();
        public string ParticipantName => participantName.Value();
        public string DispositionSequenceNumber => dispSequenceNo.Value();
        public string DispositionNumber => dispositionNumber.Value();
        public string DispositionType => dispositionType.Value();
        public string DispositionDate => dispositionDate.Value();
        public string Shares => shares.Value();
        public decimal SharesAsDecimal => decimal.Parse(Shares);
        public string DispositionPrice => dispositionPrice.Value();
        public decimal DispositionPriceAsDecimal => decimal.Parse(DispositionPrice);

        // Transaction Details
        public string BrokerFee => brokerFee.Value();
        public string Commission => commission.Value();
        public string SecFee => secFee.Value();
        public string ShippingFee => shippingFee.Value();
        public string TransactionFee => transactionFee.Value();
        public string TotalFees => totalFees.Value();
        public string FeesPaid => feesPaid.Value();


        // Disposition Information
        public EsppDispositionsDetail EnterDispositionDate(string value)
        {
            //dispositionDate.Set(value);

            // The issue here is similar to the Bug 33322 on the Stock Option Exercise page.
            // Suppose we're typing 10/10/2010 character-by-character.
            // Once "10/10/20" is entered, it's recognized as a valid date, and an API request is sent with 2020-10-10 as the date.
            // When the typing is finished, another API request is sent with 2010-10-10 as the date.
            // Now if the responses come in the opposite order (2020-10-10 first and 2010-10-10 second), the Disposition Lots table 
            // will show shares available for disposition as of 2010-10-10, contrary to what typed in the Disposition Date field.
            // In order to prevent that, we type "10/10/201" first, then wait for all requests to complete, and then type the remaining character.
            // This should guarantee that the response with the correct date comes last and becomes the one used to populate the table.
            var value1 = value.Substring(0, value.Length - 1);
            var value2 = value.Substring(value.Length - 1);
            dispositionDate.SetValue(value1);
            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(30));
            dispositionDate.SendKeys(value2);

            DiabloHelper.WaitForPendingRequestsAndDigestCycle(driver);
            return this;
        }

        public EsppDispositionsDetail EnterDispositionDate(DateTime value)
        {
            return EnterDispositionDate(DiabloHelper.Date(value));
        }

        public EsppDispositionsDetail EnterNumberOfShares(string value)
        {
            shares.Set(value);
            return this;
        }

        public EsppDispositionsDetail EnterNumberOfShares(decimal value)
        {
            return EnterNumberOfShares(value.ToString());
        }

        public EsppDispositionsDetail EnterDispositionPrice(string value)
        {
            dispositionPrice.Set(value);
            return this;
        }

        public EsppDispositionsDetail EnterDispositionPrice(decimal value)
        {
            return EnterDispositionPrice(value.ToString());
        }

        // Transaction Details

        public EsppDispositionsDetail EnterBrokerFee(string value)
        {
            brokerFee.Set(value);
            return this;
        }

        public EsppDispositionsDetail EnterBrokerFee(decimal value)
        {
            return EnterBrokerFee(value.ToString());
        }


        public EsppDispositionsDetail EnterCommision(string value)
        {
            commission.Set(value);
            return this;
        }

        public EsppDispositionsDetail EnterCommision(decimal value)
        {
            return EnterCommision(value.ToString());
        }

        public EsppDispositionsDetail EnterSecFee(string value)
        {
            secFee.Set(value);
            return this;
        }

        public EsppDispositionsDetail EnterSecFee(decimal value)
        {
            return EnterSecFee(value.ToString());
        }

        public EsppDispositionsDetail EnterShippingFee(string value)
        {
            shippingFee.Set(value);
            return this;
        }

        public EsppDispositionsDetail EnterShippingFee(decimal value)
        {
            return EnterShippingFee(value.ToString());
        }


        public EsppDispositionsDetail EnterTransactionFee(string value)
        {
            transactionFee.Set(value);
            return this;
        }

        public EsppDispositionsDetail EnterTransactionFee(decimal value)
        {
            return EnterTransactionFee(value.ToString());
        }

        public IReadOnlyList<DispositionLot> DispositionLots => dispositionPurchaseLots.Select(e => new DispositionLot(e)).ToList().AsReadOnly();

        public class DispositionLot : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(1) > div > label")]
            private IWebElement purchaseDate;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(2) > div > label")]
            private IWebElement grantDateFMV;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(3) > div > label")]
            private IWebElement purchasePriceFMV;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(4) > div > label")]
            private IWebElement purchasePrice;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(5) > div > label")]
            private IWebElement taxTreatment;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(6) > div > label")]
            private IWebElement purchaseShares;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(7) > div > label")]
            private IWebElement sharesAvailable;

            [FindsBy(How = How.Id)]
            private IWebElement lotShares;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(9) > div > label")]
            private IWebElement taxPrice;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(10) > div > label")]
            private IWebElement ordinaryIncome;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(11) > div > label")]
            private IWebElement capitalgainLoss;

#pragma warning restore 649
            #endregion

            public DispositionLot(ISearchContext context)
                : base(context)
            {
            }

            public string PurchaseDate => purchaseDate.Value();
            public string GrantDateFMV => grantDateFMV.Value();
            public string PurchasePriceFMV => purchasePriceFMV.Value();
            public string SharesAvailable => sharesAvailable.Value();
            public string PurchasePrice => purchasePrice.Value();
            public string TaxTreatment => taxTreatment.Value();
            public string PurchaseShares => purchaseShares.Value();
            public decimal SharesAvailableAsDecimal => decimal.Parse(SharesAvailable);
            public string LotShares => lotShares.Value();
            public decimal LotSharesAsDecimal => decimal.Parse(LotShares);
            public string TaxPrice => taxPrice.Value();
            public string OrdinaryIncome => ordinaryIncome.Value();
            public string CapitalgainLoss => capitalgainLoss.Value();

            public DispositionLot EnterLotShares(string value)
            {
                lotShares.Set(value);
                return this;
            }

            public DispositionLot EnterLotShares(decimal value)
            {
                return EnterLotShares(value.ToString());
            }
        }
    }
}
