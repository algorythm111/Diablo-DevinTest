using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Status.Orders
{
    public class OrderDetails : BaseEmPage<OrderDetails>
    {

#pragma warning disable 649

        [FindsBy(How = How.XPath, Using = "//a[@ui-sref='Orders']")]
        public IWebElement OrdersTabLink;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.ok()']")]
        private IWebElement CloseButton;

        #region General Information

        [FindsBy(How = How.Id)]
        public IWebElement destinationAccountNumber;

        [FindsBy(How = How.Id)]
        public IWebElement ticker;

        [FindsBy(How = How.Id)]
        public IWebElement brokerNameAtOrder1;

        [FindsBy(How = How.Id)]
        public IWebElement branchNumber;

        [FindsBy(How = How.Id)]
        public IWebElement advisorNameAtOrder;

        [FindsBy(How = How.Id)]
        public IWebElement phoneNumber;
        #endregion


        #region Order Information


        [FindsBy(How = How.Id)]
        public IWebElement orderSequenceNumber;

        [FindsBy(How = How.Id)]
        public IWebElement brokerOrderId;

        [FindsBy(How = How.Id)]
        public IWebElement orderActionType1;

        [FindsBy(How = How.Id)]
        public IWebElement orderStatus;

        [FindsBy(How = How.Id)]
        public IWebElement requestedShares1;

        [FindsBy(How = How.Id)]
        public IWebElement filledPrice;

        [FindsBy(How = How.Id)]
        public IWebElement form144Filed;

        [FindsBy(How = How.Id)]
        public IWebElement form10B51Filed;

        [FindsBy(How = How.Id)]
        public IWebElement orderActionType3;

        [FindsBy(How = How.Id)]
        public IWebElement requestedLimitPrice;

        [FindsBy(How = How.Id)]
        public IWebElement orderExpiration;

        #endregion

        #region Grant Information

        [FindsBy(How = How.Id)]
        public IWebElement awardNumber;

        [FindsBy(How = How.Id)]
        public IWebElement grantDate;

        [FindsBy(How = How.Id)]
        public IWebElement awardType;

        [FindsBy(How = How.Id)]
        public IWebElement grantPrice;
        #endregion

        #region Exercise Information

        [FindsBy(How = How.Id)]
        public IWebElement exercisedShares;

        [FindsBy(How = How.Id)]
        public IWebElement exerciseDate;

        [FindsBy(How = How.Id)]
        public IWebElement exerciseSequenceNumber;

        [FindsBy(How = How.Id)]
        public IWebElement clientExerciseId;

        [FindsBy(How = How.Id)]
        public IWebElement exerciseStatus;

        [FindsBy(How = How.Id)]
        public IWebElement hardCoded1;

        [FindsBy(How = How.Id)]
        public IWebElement hardCoded2;

        [FindsBy(How = How.Id)]
        #endregion

        #region Audit Information


        [FindsBy(How = How.Id)]
        public IWebElement companyName;

        [FindsBy(How = How.Id)]
        public IWebElement participantName;

        [FindsBy(How = How.Id)]
        public IWebElement brokerNameAtOrder2;

        [FindsBy(How = How.Id)]
        public IWebElement advisorNameAtOrder2;

        [FindsBy(How = How.Id)]
        public IWebElement professionalDesignation;

        [FindsBy(How = How.Id)]
        public IWebElement awardPaymentMethod;

        [FindsBy(How = How.Id)]
        public IWebElement taxPaymentMethod;

        [FindsBy(How = How.Id)]
        public IWebElement shareElectionMethod;

        [FindsBy(How = How.Id)]
        public IWebElement firstElectedSaveUserId;

        [FindsBy(How = How.Id)]
        public IWebElement firstElectedSaveRoleId;

        [FindsBy(How = How.Id)]
        public IWebElement firstElectedSaveDate;

        [FindsBy(How = How.Id)]
        public IWebElement orderActionType2;

        [FindsBy(How = How.Id)]
        public IWebElement lastUpdate;

        [FindsBy(How = How.Id)]
        public IWebElement brokerStatus;

        [FindsBy(How = How.Id)]
        public IWebElement statusMessage;

        [FindsBy(How = How.Id)]
        public IWebElement fixOrderId;

        [FindsBy(How = How.Id)]
        public IWebElement firstElectedSaveDate2;

        [FindsBy(How = How.Id)]
        public IWebElement orderActionType4;

        [FindsBy(How = How.Id)]
        public IWebElement lastOrderStatusUpdate;

        [FindsBy(How = How.Id)]
        public IWebElement requestedShares2;

        [FindsBy(How = How.Id)]
        public IWebElement orderComments;

        #endregion

#pragma warning restore 649

        private ILoadableComponent parentPage;
        private string id;

        public OrderDetails(IWebDriver driver)
            : this(driver, null, null) { }

        public OrderDetails(IWebDriver driver, string id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.id = id;
            this.parentPage = parentPage;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();

                throw new NotImplementedException();
                // driver.Open("", "");
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            throw new NotImplementedException();
            // return true;
        }

        public void ClickClose()
        {
            CloseButton.Click();
        }
    }
}
