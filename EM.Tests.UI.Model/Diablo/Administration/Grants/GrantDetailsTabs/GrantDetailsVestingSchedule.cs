using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    /// <summary>
    /// Vesting Schedule tab on Grant Details page
    /// </summary>
    public class GrantDetailsVestingSchedule : BaseEmPage<GrantDetailsVestingSchedule>
    {
        private const string PATH = "/em/Administration/Grants/Detail/{type}/{id}";
        private const string PATH_REGEXP = "/em/Administration/Grants/Detail/[A-Z]{3,5}/[\\d]+";
        private const string FRAGMENT = "/VestingSchedules";
        private ILoadableComponent parentPage;
        private string type;
        private string id;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.loadVestingScheduleDetail($index)']")]
        private IWebElement asOfDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.loadVestingScheduleDetail($index)']")]
        private IList<IWebElement> scheduleDates;

        /// <summary>
        /// Cell elements in the VESTING SCHEDULE SEGMENTS grid. 
        /// Fetch all of them at once because it's faster then looking one by one
        /// </summary>
        [FindsBy(How = How.CssSelector, Using = ".ui-grid-canvas .ui-grid-cell-contents")]
        private IList<IWebElement> cellContents;

#pragma warning restore 649
        #endregion

        public GrantDetailsActions Actions;
        public VestingScheduleMaintenanceActions MaintenanceActions;

        public GrantDetailsVestingSchedule(IWebDriver driver)
            : this(driver, null, null, null) { }

        public GrantDetailsVestingSchedule(IWebDriver driver, string type, string id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.type = type;
            this.id = id;
            this.parentPage = parentPage;
            this.MaintenanceActions = new VestingScheduleMaintenanceActions(driver);
            this.Actions = new GrantDetailsActions(driver);
        }

        public GrantDetailsVestingSchedule(IWebDriver driver, AwardType type, int id, ILoadableComponent parentPage)
            : this(driver, type.GetDescription(), id.ToString(), parentPage)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (getPath() != null && !driver.CurrentPathEqualsTo(getPath()))
            {
                UnableToLoadMessage = "[GrandDetailsVestingScheduleL] Invalid path: " + driver.Url;
                return false;
            }
            if (!driver.CurrentPathMatches(PATH_REGEXP))
            {
                UnableToLoadMessage = "[GrandDetailsVestingScheduleL] Path does not match regexp";
                return false;
            }
            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[GrandDetailsVestingScheduleL] Invalid fragment";
                return false;
            }
            if (ScheduleDates.Count == 0)
            {
                UnableToLoadMessage = "[GrandDetailsVestingScheduleL] Impossible number of ScheduleDates";
                return false;
            }
            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[GrandDetailsVestingScheduleL] Spinner is displayed";
                return false;
            }
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && getPath() != null)
            {
                parentPage.Load();
                driver.Open(getPath(), FRAGMENT);
            }
        }

        private string getPath()
        {
            if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(id))
            {
                return PATH.Replace("{type}", type).Replace("{id}", id);
            }
            return null;
        }

        public string AsOf
        {
            get { return asOfDate.Value(); }
        }

        public DateTime AsOfDate
        {
            get { return DiabloHelper.ParseDate(AsOf); }
        }

        public List<string> ScheduleDates
        {
            get { return scheduleDates.Select(e => e.Text).ToList(); }
        }

        public List<DateTime> ScheduleDatesAsDateTime
        {
            get { return ScheduleDates.Select(s => DiabloHelper.ParseDate(s)).ToList(); }
        }

        public void ClickScheduleDate(int index)
        {
            var list = scheduleDates;
            if (index >= list.Count)
            {
                throw new IndexOutOfRangeException("Invalid index: " + index);
            }
            list[index].Click();

            DiabloHelper.WaitForPendingRequestsAndDigestCycle(driver, TimeSpan.FromSeconds(15));
        }

        /// <summary>
        /// Get visible segments from the VESTING SCHEDULE SEGMENTS table.
        /// Note that the list displays maximum 24 items at a time.
        /// If there are mor items, the are only visible when scrolled.
        /// </summary>
        /// <returns></returns>
        private List<Segment> VisibleSegments()
        {
            var cells = cellContents;
            var count = cells.Count;

            if (count == 0 || count % 4 != 0)
            {
                throw new InvalidOperationException("count == 0 || count % 4 != 0");
            }

            var list = new List<Segment>();

            for (int i = 0; i < count; i += 4)
            {
                var number = cells[i].Value();
                var shares = cells[i + 1].Value();
                var freq = cells[i + 2].Value();
                var vest = cells[i + 3].Value();
                var s = new Segment(number, shares, freq, vest);
                list.Add(s);
            }

            return list;
        }

        /// <summary>
        /// Get all segments from the VESTING SCHEDULE SEGMENTS by scrolling the list to get all the items
        /// </summary>
        /// <returns></returns>
        public List<Segment> GetSegments()
        {
            var list = VisibleSegments();
            var added = false;
            do
            {
                added = false;
                var lastCell = cellContents.Last();
                //new Actions(driver).MoveToElement(lastCell).Perform();
                lastCell.ScrollIntoView();
                foreach (var s in VisibleSegments())
                {
                    if (!list.Contains(s))
                    {
                        list.Add(s);
                        added = true;
                    }
                }
            } while (added);
            return list;
        }


        public class Segment
        {
            public Segment(string num, string shares, string freq, string vest)
            {
                SegmentNumber = num;
                Shares = shares;
                Frequency = freq;
                VestDate = vest;
            }

            public string SegmentNumber { get; set; }
            public string Shares { get; set; }
            public string Frequency { get; set; }
            public string VestDate { get; set; }
            public int SegmentNumberAsInt { get { return int.Parse(SegmentNumber); } }
            public int SharesInt { get { return int.Parse(Shares); } }
            public decimal SharesAsDecimal { get { return decimal.Parse(Shares); } }
            public DateTime Date { get { return DiabloHelper.ParseDate(VestDate); } }

            public override int GetHashCode()
            {
                int hash = 13;
                hash = (hash * 7) + SegmentNumber.GetHashCode();
                hash = (hash * 7) + Frequency.GetHashCode();
                hash = (hash * 7) + Frequency.GetHashCode();
                hash = (hash * 7) + VestDate.GetHashCode();
                return hash;
            }

            public override bool Equals(object obj)
            {
                if (obj == null || GetType() != obj.GetType())
                    return false;

                Segment s = (Segment)obj;
                return (SegmentNumber == s.SegmentNumber) &&
                    (Shares == s.Shares) &&
                    (Frequency == s.Frequency) &&
                    (VestDate == s.VestDate);
            }
        }
    }
}
