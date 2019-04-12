using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class ModifyVestingScheduleModal : Modal<ModifyVestingScheduleModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-if='!ctrl.data.schedule.isisoNonComplicance']")]
        private IWebElement isoNonComplience;

        [FindsBy(How = How.Id)]
        private IWebElement idnumber;

        [FindsBy(How = How.Id)]
        private IWebElement sharesgranted;

        [FindsBy(How = How.CssSelector, Using = "input[name='vestingstartdate']")]
        private IWebElement vestingstartdate;

        [FindsBy(How = How.Id)]
        private IWebElement gaapmodification;

        [FindsBy(How = How.Id)]
        private IWebElement numberofrows;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addRow()']")]
        private IWebElement addRow;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'ctrl.data.schedule.vestingSegments')]")]
        private IList<IWebElement> segments;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.totalShares']")]
        private IWebElement totalShares;

#pragma warning restore 649
        #endregion

        public ModifyVestingScheduleModal(IWebDriver driver)
            : base(driver)
        {
        }

        public bool IsIsoNonComplience => isoNonComplience.IsDisplayed();
        public string IsoNonComplienceMessage => isoNonComplience.Value();

        public string IdNumber { get { return idnumber.Value(); } }
        public string Shares { get { return sharesgranted.Value(); } }
        [Obsolete]
        public int SharesAsInt => int.Parse(Shares);
        public decimal SharesAsDecimal => decimal.Parse(Shares);
        public string VestingStartDate { get { return vestingstartdate.Value(); } }
        public DateTime VestingStartDateAsDateTime => DiabloHelper.ParseDate(VestingStartDate);
        public string TotalShares { get { return totalShares.Value(); } }
        public decimal TotalSharesAsDecimal => decimal.Parse(TotalShares);

        public CheckboxElement GaapModification => new CheckboxElement(gaapmodification);

        public ModifyVestingScheduleModal EnterRows(string value)
        {
            numberofrows.Set(value);
            return this;
        }

        public ModifyVestingScheduleModal ClickAddRow()
        {
            addRow.Click();
            return this;
        }

        public ModifyVestingScheduleModal AddRows(int value)
        {
            return EnterRows(value.ToString()).ClickAddRow();
        }

        public GrantDetailsVestingSchedule Save()
        {
            ClickSave();
            new Alert(driver).ExpectingSucccess().Load(); // added 3/1/2018
            return new GrantDetailsVestingSchedule(driver).Load();
        }

        [Obsolete("Remove after resolving Bug 31716:UX - Error while saving custom vesting schedule")]
        public GrantDetailsVestingSchedule SaveIgnoringError()
        {
            ClickSave();
            new Alert(driver).Load();
            driver.Navigate().Refresh();
            return new GrantDetailsVestingSchedule(driver).Load();
        }

        public GrantDetailsVestingSchedule Exit()
        {
            ClickExit();
            return new GrantDetailsVestingSchedule(driver).Load();
        }

        public IReadOnlyList<Segment> Segments => segments.Select(e => new Segment(e)).ToList().AsReadOnly();

        public class Segment : BaseComponent
        {

            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "[ng-model='schedule.segmentNumber']")]
            private IWebElement segmentNumber;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='schedule.shares']")]
            private IWebElement shares;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='vm.dateModel']")]
            private IWebElement date;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteSegment($index)']")]
            private IWebElement delete;

#pragma warning restore 649
            #endregion

            private readonly ISearchContext container;

            public Segment(ISearchContext container) : base(container)
            {
                this.container = container;
            }

            public string SegmentNumber { get { return segmentNumber.Value(); } }
            public string Shares { get { return shares.Value(); } }
            [Obsolete]
            public int SharesAsInt => int.Parse(Shares);
            public decimal SharesAsDecimal => decimal.Parse(Shares);
            public string Date { get { return date.Value(); } }
            public DateTime VestDateAsDateTime { get { return DiabloHelper.ParseDate(Date); } }

            public Segment EnterShares(string value)
            {
                shares.Set(value);
                return this;
            }

            public Segment EnterShares(decimal value)
            {
                return EnterShares(value.ToString());
            }

            public Segment EnterVestDate(string value)
            {
                date.Set(value);
                return this;
            }

            public Segment EnterVestDate(DateTime value)
            {
                return EnterVestDate(DiabloHelper.Date(value));
            }

            public void Delete()
            {
                delete.Click();
            }

            public bool SharesEnabled { get { return shares.Enabled; } }
            public bool DateEnabled { get { return date.Enabled; } }
        }
    }
}
