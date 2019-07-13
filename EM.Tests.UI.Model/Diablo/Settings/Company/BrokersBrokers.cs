using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class BrokersBrokers : UiAccordeonSection<BrokersBrokers>
    {
        #region Elements
#pragma warning disable 649
        [FindsBy(How = How.Id)]
        IWebElement brokerAddition;

        [FindsBy(How = How.Id)]
        IWebElement brokerSelected;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addBrokerToCompany()']")]
        IWebElement addSelectedBroker;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.companySvc.removeSelectedBrokers()']")]
        IWebElement removeSelected;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addNewBrokerTable()']")]
        IWebElement addBroker;

        [FindsBy(How = How.CssSelector, Using = "div.form table.table-condensed.table-striped.table-bordered [ng-repeat-start='broker in ctrl.companySvc.options.companybrokers']")]
        IList<IWebElement> brokers;

#pragma warning restore 649
        #endregion


        readonly ILineWriter output;

        public BrokersBrokers(IWebElement element, ILineWriter output)
            : base(element, output)
        {
            this.output = output;
            PageFactory.InitElements(element, this);
        }

        public IReadOnlyList<BrokerRecord> Brokers => brokers.Select(e => new BrokerRecord(e, output)).ToList().AsReadOnly();

        public string SelectedBroker { get { return brokerSelected.GetSelectedOption(); } set { new SelectElement(brokerSelected).SelectByText(value); } }

        public BrokersBrokers AddRecordClick()
        {
            addBroker.ClickOnceReady();
            brokerAddition.WaitDisplayed();
            return this;
        }

        public BrokersBrokers RemoveSelectedClick()
        {
            removeSelected.Click();
            return this;
        }

        public BrokersBrokers AddBroker()
        {
            var count = Brokers.Count;
            addSelectedBroker.ClickOnceReady();
            var wait = new DefaultWait<IReadOnlyList<BrokerRecord>>(Brokers) { Timeout = TimeSpan.FromSeconds(10) };
            wait.Until(e => Brokers.Count > count);
            return this;
        }

        public class BrokerRecord
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.Name, Using = "brokerId")]
            IWebElement brokerSelect;

            [FindsBy(How = How.CssSelector, Using = ".vertical-align-middle.ng-binding")]
            IWebElement brokerName;

            [FindsBy(How = How.Name, Using = "dbns-defaultNon16")]
            IWebElement defaultNon16Sec;

            [FindsBy(How = How.Name, Using = "dbs-default16")]
            IWebElement default16Sec;

            [FindsBy(How = How.Name, Using = "fbns-fixNon16")]
            IWebElement fixNon16Sec;

            [FindsBy(How = How.Name, Using = "fbs-fix16")]
            IWebElement fix16Sec;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='broker.nonSection16FAFacilitatesSDS']")]
            IWebElement sdsNon16Sec;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='broker.section16FAFacilitatesSDS']")]
            IWebElement sds16Sec;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='broker.nonSection16FAFacilitatesNonSDS']")]
            IWebElement nonSdsNon16Sec;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='broker.section16FAFacilitatesNonSDS']")]
            IWebElement nonSds16Sec;

#pragma warning restore 649
            #endregion

            readonly IWebElement container;
            readonly ILineWriter output;

            public BrokerRecord(IWebElement container, ILineWriter output)
            {
                PageFactory.InitElements(container, this);
                this.container = container;
                this.output = output;
            }


            public string BrokerName => brokerName.Text;

            public bool BrokerSelected { get { return brokerSelect.Selected; } set { if (value) new RadioButton(brokerSelect).Select(); else new RadioButton(brokerSelect).Deselect(); } }
            public bool DefaultNon16Sec { get { return defaultNon16Sec.Selected; } set { if (value) new RadioButton(defaultNon16Sec).Select(); else new RadioButton(defaultNon16Sec).Deselect(); } }
            public bool Default16Sec { get { return default16Sec.Selected; } set { if (value) new RadioButton(default16Sec).Select(); else new RadioButton(default16Sec).Deselect(); } }
            public bool FixNon16Sec { get { return fixNon16Sec.Selected; } set { if (value) new RadioButton(fixNon16Sec).Select(); else new RadioButton(fixNon16Sec).Deselect(); } }
            public bool Fix16Sec { get { return fix16Sec.Selected; } set { if (value) new RadioButton(fix16Sec).Select(); else new RadioButton(fix16Sec).Deselect(); } }
            public bool SdsNon16Sec { get { return sdsNon16Sec.Selected; } set { if (value) new RadioButton(sdsNon16Sec).Select(); else new RadioButton(sdsNon16Sec).Deselect(); } }
            public bool Sds16Sec { get { return sds16Sec.Selected; } set { if (value) new RadioButton(sds16Sec).Select(); else new RadioButton(sds16Sec).Deselect(); } }
            public bool NonSdsNon16Sec { get { return nonSdsNon16Sec.Selected; } set { if (value) new RadioButton(nonSdsNon16Sec).Select(); else new RadioButton(nonSdsNon16Sec).Deselect(); } }
            public bool NonSds16Sec { get { return nonSds16Sec.Selected; } set { if (value) new RadioButton(nonSds16Sec).Select(); else new RadioButton(nonSds16Sec).Deselect(); } }
        }
    }
}
