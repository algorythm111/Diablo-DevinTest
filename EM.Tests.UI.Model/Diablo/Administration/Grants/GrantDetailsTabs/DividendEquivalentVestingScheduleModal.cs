using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class DividendEquivalentVestingScheduleModal : Modal<DividendEquivalentVestingScheduleModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement grantNumber;

        [FindsBy(How = How.Id)]
        private IWebElement recordDate;

        [FindsBy(How = How.Id)]
        private IWebElement deSequenceNumber;

        [FindsBy(How = How.Id)]
        private IWebElement deus;

        [FindsBy(How = How.Id)]
        private IWebElement vested;

        [FindsBy(How = How.Id)]
        private IWebElement unvested;

        [FindsBy(How = How.Id)]
        private IWebElement cancelled;

        [FindsBy(How = How.Id)]
        private IWebElement deVestMethod;

        [FindsBy(How = How.Id)]
        private IWebElement asOfDate;

        [FindsBy(How = How.Id)]
        private IWebElement sharetotal;

        [FindsBy(How = How.CssSelector, Using = ".row[ng-repeat^='segment in ctrl.deuVestingScheduleDetails.deVestingSegments']")]
        private IList<IWebElement> segments;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveVestingSchedule()']")]
        private IWebElement saveVestingScheduleButton;

#pragma warning restore 649
        #endregion // Elements

        public string GrantNumber => grantNumber.Value();
        public DateTime RecordDate => DiabloHelper.ParseDate(recordDate.Value());
        public string DeSequenceNumber => deSequenceNumber.Value();
        public decimal Deus => decimal.Parse(deus.Value(), NumberStyles.AllowThousands);
        public decimal Vested => decimal.Parse(vested.Value(), NumberStyles.AllowThousands);
        public decimal Unvested => decimal.Parse(unvested.Value(), NumberStyles.AllowThousands);
        public decimal Cancelled => decimal.Parse(cancelled.Value(), NumberStyles.AllowThousands);
        public string AsOfDate => asOfDate.Value();
        public void SelectAsOfDate(DateTime value) => asOfDate.Set(DiabloHelper.Date(value));
        public decimal ShareTotal => GetDecimal(sharetotal);

        private DividendEquivalentVestingMethod VestingMethod => deVestMethod.Value().GetValueFromDescription<DividendEquivalentVestingMethod>();

        public IReadOnlyList<Segment> Segments => segments.Select(e => new Segment(e)).ToList().AsReadOnly();

        public DividendEquivalentVestingScheduleModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(grantNumber);
            this.ElementDisplayed(saveVestingScheduleButton);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[DividendEquivalentVestingScheduleModal] Spinner is displayed";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        public GrantDetailsTransactions Save()
        {
            saveVestingScheduleButton.ClickOnceReady();
            WaitForClose();
            new Alert(driver).ExpectingSuccess().Load();
            return new GrantDetailsTransactions(driver).Load();
        }

        public Alert SaveExpectingError()
        {
            saveVestingScheduleButton.ClickOnceReady();
            return new Alert(driver).ExpectingError().Load();
        }

        public GrantDetailsTransactions Exit()
        {
            ClickExitModal();
            return new GrantDetailsTransactions(driver).Load();
        }

        public class Segment : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "[ng-value='segment.seg']")]
            private IWebElement segmentNumber;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='segment.shares']")]
            private IWebElement shares;

            [FindsBy(How = How.CssSelector, Using = "[ng-value='segment.frequency']")]
            private IWebElement frequency;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='segment.vestDate']")]
            private IWebElement vestDate;

#pragma warning restore 649
            #endregion

            private readonly ISearchContext container;

            public Segment(ISearchContext container)
                : base(container)
            {
                this.container = container;
            }

            public string SegmentNumber => segmentNumber.Value();
            public string Shares => shares.Value();
            public string Frequency => frequency.Value();
            public decimal SharesAsDecimal => decimal.Parse(Shares);
            public string VestDate => vestDate.Value();
            public DateTime VestDateAsDateTime => DiabloHelper.ParseDate(VestDate);

            public Segment EnterShares(string value)
            {
                shares.Set(value);
                return this;
            }

            public Segment EnterShares(decimal value)
            {
                return EnterShares(value.ToString());
            }

            public bool SharesEnabled => shares.Enabled;
            public bool SharesReadOnly => shares.IsReadOnly();
        }
    }
}
