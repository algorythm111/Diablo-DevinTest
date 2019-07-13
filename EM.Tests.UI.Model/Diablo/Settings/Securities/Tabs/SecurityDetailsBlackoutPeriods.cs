using EM.DTO.Securities;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Components.ErrorCollector;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class SecurityDetailsBlackoutPeriods : SlowLoadableComponentEx<SecurityDetailsBlackoutPeriods>
    {
        private const string PATH_START = "/em/Settings/Securities/Detail/";
        private const string FRAGMENT = "/BlackoutPeriods";

#pragma warning disable 649

        // Add form elements
        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newBlackoutPeriodForm']//*[@ng-model='ctrl.period.name']")]
        IWebElement blackoutPeriodName;

        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newBlackoutPeriodForm']//*[@date-model='ctrl.period.blackoutStart']//input")]
        IWebElement blackoutStartDate;

        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newBlackoutPeriodForm']//*[@date-model='ctrl.period.blackoutEnd']//input")]
        IWebElement blackoutEndDate;

        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newBlackoutPeriodForm']//*[@ng-click='ctrl.addBlackoutPeriod()']")]
        IWebElement addNew;

        // List of added blackouts
        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'securityDetail.blackoutPeriods')]")]
        IList<IWebElement> Entries;

#pragma warning restore 649

        readonly int id;
        readonly ILoadableComponent parentPage;
        readonly string path;

        public SecurityDetailsBlackoutPeriods(IWebDriver driver, ILineWriter output) : this(driver, output, -1, null) { }

        /// <summary>
        /// Security Details / Blackout Periods tab
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="output"></param>
        /// <param name="id"></param>
        /// <param name="parentPage"></param>
        public SecurityDetailsBlackoutPeriods(IWebDriver driver, ILineWriter output, int id, ILoadableComponent parentPage)
            : base(driver, output, TimeSpan.FromSeconds(10))
        {
            PageFactory.InitElements(driver, this);

            this.id = id;
            this.parentPage = parentPage;
            this.path = id > 0 ? PATH_START + id : null;

        }

        protected override void ExecuteLoad()
        {
            if (id > 0 && parentPage != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (id > 0) this.PathEqual(driver, path);
            this.FragmentEqual(driver, FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[BlackoutPeriods] Spinner is displayed";
                return false;
            }
            output.WriteLine("[BlackoutPeriods] Loaded!");
            return true;
        }

        public bool PeriodNameDisplayed => blackoutPeriodName.IsDisplayed();

        public SecurityDetailsBlackoutPeriods EnterPeriodName(string value)
        {
            blackoutPeriodName.ClearAndSendKey(value);
            return this;
        }

        public SecurityDetailsBlackoutPeriods EnterBeginDate(string value)
        {
            blackoutStartDate.ClearAndSendKey(value);
            return this;
        }

        public SecurityDetailsBlackoutPeriods EnterBeginDate(DateTime value)
        {
            return EnterBeginDate(DiabloHelper.Date(value));
        }

        public SecurityDetailsBlackoutPeriods EnterEndDate(string value)
        {
            blackoutEndDate.ClearAndSendKey(value);
            return this;
        }

        public SecurityDetailsBlackoutPeriods EnterEndDate(DateTime value)
        {
            return EnterEndDate(DiabloHelper.Date(value));
        }

        public SecurityDetailsBlackoutPeriods AddNew()
        {
            addNew.Click();
            return this;
        }

        public SecurityDetailsBlackoutPeriods AddNew(string name, DateTime beginDate, DateTime endDate)
        {
            EnterPeriodName(name);
            EnterBeginDate(DiabloHelper.Date(beginDate));
            EnterEndDate(DiabloHelper.Date(endDate));
            return AddNew();
        }

        public IReadOnlyList<Item> Items
        {
            get { return Entries.Select(e => new Item(e, driver, output)).ToList(); }
        }

        public class Item
        {
#pragma warning disable 649
            [FindsBy(How = How.CssSelector, Using = "[ng-model='period.name']")]
            IWebElement periodName;

            [FindsBy(How = How.XPath, Using = "//*[@date-model='period.blackoutStart']//input")]
            IWebElement startDate;

            [FindsBy(How = How.XPath, Using = "//*[@date-model='period.blackoutEnd']//input")]
            IWebElement endDate;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addBlackoutPeriodGroup(period)']")]
            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addBlackoutPeriodGroup($index)']")]
            IWebElement addEditGroup;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteBlackoutPeriod($index)']")]
            IWebElement delete;
#pragma warning restore 649

            readonly IWebDriver driver;
            readonly IWebElement container;
            readonly ILineWriter output;

            public Item(IWebElement container, IWebDriver driver, ILineWriter output)
            {
                PageFactory.InitElements(container, this);
                this.container = container;
                this.driver = driver;
                this.output = output;
            }

            // getters
            public string PeriodNameValue { get { return periodName.Value(); } set { periodName.ClearAndSendKey(value); } }
            public string BeginDateValue { get { return startDate.Value(); } set { startDate.ClearAndSendKey(value); } }
            public string EndDateValue { get { return endDate.Value(); } set { endDate.ClearAndSendKey(value); } }

            // flagged
            public bool PeriodNameFlagged => DiabloHelper.IsInvalid(periodName);
            public bool BeginDateFlagged => DiabloHelper.IsInvalid(startDate);
            public bool EndDateFlagged => DiabloHelper.IsInvalid(endDate);

            public Item EnterPeriodName(string value)
            {
                periodName.ClearAndSendKey(value);
                return this;
            }

            public Item EnterBeginDate(string value)
            {
                startDate.ClearAndSendKey(value);
                return this;
            }

            public Item EnterBeginDate(DateTime value)
            {
                return EnterBeginDate(DiabloHelper.Date(value));
            }


            public Item EnterEndDate(string value)
            {
                endDate.ClearAndSendKey(value);
                return this;
            }

            public Item EnterEndDate(DateTime value)
            {
                return EnterEndDate(DiabloHelper.Date(value));
            }

            public BlackoutPeriodsGroup AddEditGroup()
            {
                addEditGroup.Click();
                return new BlackoutPeriodsGroup(driver, output).Load();
            }

            public void ClickDelete()
            {
                delete.Click();
            }
        }

        public void GenerateDataForValidation(SecurityDTO dto)
        {
            var blackoutPeriod = dto.BlackoutPeriods.FirstOrDefault();
            if (blackoutPeriod != null)
            {
                EnterPeriodName(blackoutPeriod.Name);
                EnterBeginDate(blackoutPeriod.BlackoutStart);
                EnterEndDate(blackoutPeriod.BlackoutEnd);
            }
        }

        public SecurityDetailsBlackoutPeriods EnterData(SecurityDTO dto)
        {
            var blackoutPeriod = dto.BlackoutPeriods.FirstOrDefault();
            if (blackoutPeriod != null)
            {
                EnterPeriodName(blackoutPeriod.Name);
                EnterBeginDate(blackoutPeriod.BlackoutStart);
                EnterEndDate(blackoutPeriod.BlackoutEnd);
                AddNew();

                var blackoutGroup = Items.Last().AddEditGroup();
                if (blackoutPeriod.IgnoreTerminationNonSection16Insiders)
                    blackoutGroup.IgnoreInsiders.Select();
                if (blackoutPeriod.BlackoutMethods.Contains("Sell All"))
                    blackoutGroup.SellAll.Select();
                if (blackoutPeriod.BlackoutMethods.Contains("Sell Remaining"))
                    blackoutGroup.SellRemaining.Select();
                if (blackoutPeriod.BlackoutMethods.Contains("Sell To Cover"))
                    blackoutGroup.SellToCover.Select();
                if (blackoutPeriod.BlackoutMethods.Contains("Stock Swap"))
                    blackoutGroup.StockSwap.Select();
                if (blackoutPeriod.BlackoutMethods.Contains("Withhold To Cover"))
                    blackoutGroup.WithholdToCover.Select();
                if (blackoutPeriod.BlackoutMethods.Contains("Cash"))
                    blackoutGroup.Cash.Select();
                if (blackoutPeriod.BlackoutMethods.Contains("Account"))
                    blackoutGroup.Account.Select();
                if (blackoutPeriod.BlackoutMethods.Contains("Payroll"))
                    blackoutGroup.Payroll.Select();
                if (blackoutPeriod.BlackoutMethods.Contains("Loan"))
                    blackoutGroup.Loan.Select();

                if (blackoutPeriod.BlackoutAssignment.AllEquityHolders)
                {
                    if (!blackoutGroup.AllEquityHolders.Selected)
                        blackoutGroup.AllEquityHolders.Select();
                }
                else
                {
                    var equityHolders = blackoutGroup.DeselectAllEquityHolders();
                    //insider group
                    if (blackoutPeriod.BlackoutAssignment.Insiders)
                        equityHolders.BlackoutInsider.Select();
                    if (blackoutPeriod.BlackoutAssignment.Section16Insiders)
                        equityHolders.Section16Insider.Select();
                    if (blackoutPeriod.BlackoutAssignment.Directors)
                        equityHolders.Director.Select();
                    if (blackoutPeriod.BlackoutAssignment.NamedExecutives)
                        equityHolders.NamedExecutive.Select();
                    if (blackoutPeriod.BlackoutAssignment.Officers)
                        equityHolders.Officers.Select();
                    if (blackoutPeriod.BlackoutAssignment.TenPercentShareholders)
                        equityHolders.TenPercentShareHolders.Select();

                    //departments
                    if (equityHolders.Departmants != null && equityHolders.Departmants.Any())
                        for (var i = 0; i < (equityHolders.Departmants.Count > 2 ? 2 : equityHolders.Departmants.Count); i++)
                        {
                            equityHolders.Department(i).Select();
                        }
                    //title
                    if (equityHolders.Titles != null && equityHolders.Titles.Any())
                        for (var i = 0; i < (equityHolders.Titles.Count > 2 ? 2 : equityHolders.Titles.Count); i++)
                        {
                            equityHolders.Title(i).Select();
                        }
                    //branch
                    if (equityHolders.Branches != null && equityHolders.Branches.Any())
                        for (var i = 0; i < (equityHolders.Branches.Count > 2 ? 2 : equityHolders.Branches.Count); i++)
                        {
                            equityHolders.Branch(i).Select();
                        }
                    //sections
                    if (equityHolders.Sections != null && equityHolders.Sections.Any())
                        for (var i = 0; i < (equityHolders.Sections.Count > 2 ? 2 : equityHolders.Sections.Count); i++)
                        {
                            equityHolders.Section(i).Select();
                        }
                    //experience groups
                    if (equityHolders.Groups != null && equityHolders.Groups.Any())
                        for (var i = 0; i < (equityHolders.Groups.Count > 2 ? 2 : equityHolders.Groups.Count); i++)
                        {
                            equityHolders.Group(i).Select();
                        }
                }
                return blackoutGroup.SaveAndClose();
            }
            return this;
        }

        public SecurityDetailsBlackoutPeriods UpdateData(SecurityDTO dto)
        {
            var blackoutPeriod = dto.BlackoutPeriods.FirstOrDefault();
            if (blackoutPeriod != null)
            {
                Items[0].PeriodNameValue = blackoutPeriod.Name;
                Items[0].EnterBeginDate(blackoutPeriod.BlackoutStart);
                Items[0].EnterEndDate(blackoutPeriod.BlackoutEnd);

                var blackoutGroup = Items.Last().AddEditGroup();
                //reset
                if (blackoutPeriod.IgnoreTerminationNonSection16Insiders)
                    blackoutGroup.IgnoreInsiders.Select();
                else
                    blackoutGroup.IgnoreInsiders.Deselect();
                if (blackoutPeriod.BlackoutMethods.Contains("Sell All"))
                    blackoutGroup.SellAll.Select();
                else
                    blackoutGroup.SellAll.Deselect();
                if (blackoutPeriod.BlackoutMethods.Contains("Sell Remaining"))
                    blackoutGroup.SellRemaining.Select();
                else
                    blackoutGroup.SellRemaining.Deselect();
                if (blackoutPeriod.BlackoutMethods.Contains("Sell To Cover"))
                    blackoutGroup.SellToCover.Select();
                else
                    blackoutGroup.SellToCover.Deselect();
                if (blackoutPeriod.BlackoutMethods.Contains("Stock Swap"))
                    blackoutGroup.StockSwap.Select();
                else
                    blackoutGroup.StockSwap.Deselect();
                if (blackoutPeriod.BlackoutMethods.Contains("Withhold To Cover"))
                    blackoutGroup.WithholdToCover.Select();
                else
                    blackoutGroup.WithholdToCover.Deselect();
                if (blackoutPeriod.BlackoutMethods.Contains("Cash"))
                    blackoutGroup.Cash.Select();
                else
                    blackoutGroup.Cash.Deselect();
                if (blackoutPeriod.BlackoutMethods.Contains("Account"))
                    blackoutGroup.Account.Select();
                else
                    blackoutGroup.Account.Deselect();
                if (blackoutPeriod.BlackoutMethods.Contains("Payroll"))
                    blackoutGroup.Payroll.Select();
                else
                    blackoutGroup.Payroll.Deselect();
                if (blackoutPeriod.BlackoutMethods.Contains("Loan"))
                    blackoutGroup.Loan.Select();
                else
                    blackoutGroup.Loan.Deselect();

                if (blackoutPeriod.BlackoutAssignment.AllEquityHolders)
                {
                    blackoutGroup.AllEquityHolders.Select();
                }
                else
                {
                    var equityHolders = blackoutGroup.DeselectAllEquityHolders();
                    if (blackoutPeriod.BlackoutAssignment.Insiders)
                        equityHolders.BlackoutInsider.Select();
                    else
                        equityHolders.BlackoutInsider.Deselect();
                    if (blackoutPeriod.BlackoutAssignment.Section16Insiders)
                        equityHolders.Section16Insider.Select();
                    else
                        equityHolders.Section16Insider.Deselect();
                    if (blackoutPeriod.BlackoutAssignment.Directors)
                        equityHolders.Director.Select();
                    else
                        equityHolders.Director.Deselect();
                    if (blackoutPeriod.BlackoutAssignment.NamedExecutives)
                        equityHolders.NamedExecutive.Select();
                    else
                        equityHolders.NamedExecutive.Deselect();
                    if (blackoutPeriod.BlackoutAssignment.Officers)
                        equityHolders.Officers.Select();
                    else
                        equityHolders.Officers.Deselect();
                    if (blackoutPeriod.BlackoutAssignment.TenPercentShareholders)
                        equityHolders.TenPercentShareHolders.Select();
                    else
                        equityHolders.TenPercentShareHolders.Deselect();

                    //for index
                    int i;
                    //departments
                    if (equityHolders.Departmants != null && equityHolders.Departmants.Any())
                    {
                        i = equityHolders.Departmants.Count > 2 ? 1 : 0;
                        equityHolders.Department(i).Select();
                    }
                    //title
                    if (equityHolders.Titles != null && equityHolders.Titles.Any())
                    {
                        i = equityHolders.Sections.Count > 2 ? 1 : 0;
                        equityHolders.Title(i).Select();
                    }
                    //branch
                    if (equityHolders.Branches != null && equityHolders.Branches.Any())
                    {
                        i = equityHolders.Branches.Count > 2 ? 1 : 0;
                        equityHolders.Branch(i).Select();
                    }
                    //sections
                    if (equityHolders.Sections != null && equityHolders.Sections.Any())
                    {
                        i = equityHolders.Sections.Count > 2 ? 1 : 0;
                        equityHolders.Section(i).Select();
                    }
                    //experience groups
                    if (equityHolders.Groups != null && equityHolders.Groups.Any())
                    {
                        i = equityHolders.Groups.Count > 2 ? 1 : 0;
                        equityHolders.Group(i).Select();
                    }
                }
                return blackoutGroup.SaveAndClose();
            }
            return this;
        }

        public ErrorsCollector AssertsOnSave(SecurityDTO dto)
        {
            var Errors = new ErrorsCollector();
            var blackoutPeriod = dto.BlackoutPeriods.FirstOrDefault();
            if (blackoutPeriod != null)
            {
                var expectedValue = blackoutPeriod.Name;
                var actualValue = Items.Last().PeriodNameValue;
                if (expectedValue != actualValue)
                    Errors.CollectOne($"Name value should be '{expectedValue}', but actually '{actualValue}'", "Name");
                expectedValue = DiabloHelper.Date(blackoutPeriod.BlackoutStart);
                actualValue = Items.Last().BeginDateValue;
                if (expectedValue != actualValue)
                    Errors.CollectOne($"BlackoutStart value should be '{expectedValue}', but actually '{actualValue}'", "BlackoutStart");
                expectedValue = DiabloHelper.Date(blackoutPeriod.BlackoutEnd);
                actualValue = Items.Last().EndDateValue;
                if (expectedValue != actualValue)
                    Errors.CollectOne($"BlackoutEnd value should be '{expectedValue}', but actually '{actualValue}'", "BlackoutEnd");

                var blackoutGroup = Items.Last().AddEditGroup();

                Errors.Add(AssertCheckbox(blackoutPeriod.IgnoreTerminationNonSection16Insiders, blackoutGroup.IgnoreInsiders.Selected, "Ignore Insiders"));
                Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutMethods.Contains("Sell All"), blackoutGroup.SellAll.Selected, "Sell All"));
                Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutMethods.Contains("Sell Remaining"), blackoutGroup.SellRemaining.Selected, "Sell Remaining"));
                Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutMethods.Contains("Sell To Cover"), blackoutGroup.SellToCover.Selected, "Sell To Cover"));
                Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutMethods.Contains("Stock Swap"), blackoutGroup.StockSwap.Selected, "Stock Swap"));
                Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutMethods.Contains("Withhold To Cover"), blackoutGroup.WithholdToCover.Selected, "Withhold To Cover"));
                Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutMethods.Contains("Cash"), blackoutGroup.Cash.Selected, "Cash"));
                Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutMethods.Contains("Account"), blackoutGroup.Account.Selected, "Account"));
                Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutMethods.Contains("Payroll"), blackoutGroup.Payroll.Selected, "Payroll"));
                Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutMethods.Contains("Loan"), blackoutGroup.Loan.Selected, "Loan"));

                var equityHolders = new BlackoutPeriodsEholders(driver, output);
                if (blackoutPeriod.BlackoutAssignment.AllEquityHolders)
                {
                    Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutAssignment.AllEquityHolders, blackoutGroup.AllEquityHolders.Selected, "AllEquityHolders"));
                    if (!equityHolders.BlackoutInsider.Selected)
                        Errors.CollectOne("GroupsInsiderGroupsBlackoutInsider should be NULL", "GroupsInsiderGroupsBlackoutInsider");
                    if (!equityHolders.Section16Insider.Selected)
                        Errors.CollectOne("GroupsInsiderGroupsSection16Insider should be NULL", "GroupsInsiderGroupsSection16Insider");
                    if (!equityHolders.Director.Selected)
                        Errors.CollectOne("GroupsInsiderGroupsDirector should be NULL", "GroupsInsiderGroupsDirector");
                    if (!equityHolders.NamedExecutive.Selected)
                        Errors.CollectOne("GroupsInsiderGroupsNamedExecutive should be NULL", "GroupsInsiderGroupsNamedExecutive");
                    if (!equityHolders.Officers.Selected)
                        Errors.CollectOne("GroupsInsiderGroupsOfficers should be NULL", "GroupsInsiderGroupsOfficers");
                    if (!equityHolders.TenPercentShareHolders.Selected)
                        Errors.CollectOne("GroupsInsiderGroupsTenPercentShareHolders should be NULL", "GroupsInsiderGroupsTenPercentShareHolders");
                    if (equityHolders.Departmants.Count > 0)
                        Errors.CollectOne("GroupsDepartments should be NULL", "GroupsDepartments");
                    if (equityHolders.Titles.Count > 0)
                        Errors.CollectOne("GroupsTitles should be NULL", "GroupsTitles");
                    if (equityHolders.Branches.Count > 0)
                        Errors.CollectOne("GroupsBranches should be NULL", "GroupsBranches");
                    if (equityHolders.Sections.Count > 0)
                        Errors.CollectOne("GroupsSections should be NULL", "GroupsSections");
                    if (equityHolders.Groups.Count > 0)
                        Errors.CollectOne("GroupsExperienceGroups should be NULL", "GroupsExperienceGroups");
                }
                else
                {
                    Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutAssignment.AllEquityHolders, blackoutGroup.AllEquityHolders.Selected, "All Equity Holders"));
                    Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutAssignment.Insiders, equityHolders.BlackoutInsider.Selected, "BlackoutInsider"));
                    Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutAssignment.Section16Insiders, equityHolders.Section16Insider.Selected, "Section16Insider"));
                    Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutAssignment.Directors, equityHolders.Director.Selected, "Director"));
                    Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutAssignment.NamedExecutives, equityHolders.NamedExecutive.Selected, "NamedExecutive"));
                    Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutAssignment.Officers, equityHolders.Officers.Selected, "Officers"));
                    Errors.Add(AssertCheckbox(blackoutPeriod.BlackoutAssignment.TenPercentShareholders, equityHolders.TenPercentShareHolders.Selected, "TenPercentShareHolders"));
                }
                blackoutGroup.Cancel();
            }
            return Errors;
        }

        ErrorsCollector AssertCheckbox(bool expectedValue, bool actualValue, string field)
        {
            var Errors = new ErrorsCollector();
            if (expectedValue != actualValue)
                Errors.CollectOne($"Value of '{field}' should be {expectedValue}, but {actualValue}", field);
            return Errors;
        }
    }
}
