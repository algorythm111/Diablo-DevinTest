using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class ReportLaunchPage : BaseEmPage<ReportLaunchPage>
    {
        private const string PATH_START = "/em/Reports/LaunchReport/";
        private static readonly Regex ReportCodeRegex = new Regex(@"(?<=/Reports/LaunchReport/)([\dA-Z_]+)(?=$)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "h1 span.ng-binding")]
        private IWebElement reportTitle;

        [FindsBy(How = How.Id, Using = "Include Grants:cb")]
        private IWebElement incudeGrants;

        [FindsBy(How = How.XPath, Using = "//div[@class='card-heading']")]
        private IWebElement formHeader;

        [FindsBy(How = How.XPath, Using = "//div[contains(@class, 'report-multiselect-group')]")]
        private IList<IWebElement> MultiselectGroupControl;

        [FindsBy(How = How.XPath, Using = "//div[@class='form form-group']")]
        private IList<IWebElement> MultiselectCategorizationControl;

        //GrantNumbeDialog
        [FindsBy(How = How.CssSelector, Using = "search-and-add[input-id='Grant Number:'] span.report-searchAndAdd-btn")]
        private IWebElement grantNumberPlusButton;

        [FindsBy(How = How.Id, Using = "Grant Number:")]
        private IWebElement grantNumberInput;

        [FindsBy(How = How.CssSelector, Using = "search-and-add[input-id='Participant Name:'] span.report-searchAndAdd-btn")]
        private IWebElement participantPlusButton;

        [FindsBy(How = How.Id, Using = "Participant Name:")]
        private IWebElement participantInput;

        [FindsBy(How = How.Id, Using = "Price Range:txt")]
        [FindsBy(How = How.Id, Using = "Price Range (SEPARATE WITH COMMAS: 0-5, 5.01-10)txt")]
        private IWebElement priceRange;

        //ReportParams
        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='(i,filter) in ctrl.reportService.reportFilterObj.filters track by filter.filterName']")]
        private IList<IWebElement> reportFilters;

        [FindsBy(How = How.Id, Using = "Report Type:-dropdown")]
        [FindsBy(How = How.Name, Using = "Report Type:")] // For some reason the above locator does not work in Firefox. Use alternative.
        private IWebElement reportType;

        [FindsBy(How = How.Id)]
        private IWebElement fiscalPeriods;

        [FindsBy(How = How.Id)]
        private IWebElement fiscalPeriods2;

        [FindsBy(How = How.Id, Using = "DateRangeFrom-ReportDateRange")]
        private IWebElement reportDateRangeFrom;

        [FindsBy(How = How.Id, Using = "DateRangeTo-ReportDateRange")]
        private IWebElement reportDateRangeTo;

        [FindsBy(How = How.Id, Using = "DateRangeFrom-PlanAwardDates")]
        private IWebElement awardDateRangeFrom;

        [FindsBy(How = How.Id, Using = "DateRangeTo-PlanAwardDates")]
        private IWebElement awardDateRangeTo;

        [FindsBy(How = How.Id, Using = "Monthly/Quarterly/Yearly:-dropdown")]
        private IWebElement reportPeriod;

        [FindsBy(How = How.Id, Using = "Security:-dropdown")]
        private IWebElement securityDropdown;

        [FindsBy(How = How.Id)]
        private IWebElement isSummary;

        [FindsBy(How = How.Id, Using = "Equityholder ID:txt")]
        [FindsBy(How = How.Name, Using = "Equityholder ID:txt")] // firefox
        private IWebElement equityHolderId;

        [FindsBy(How = How.Id, Using = "Retirement Eligible Awards Only:cb")]
        [FindsBy(How = How.XPath, Using = "[@id='Retirement Eligible Awards Only:cb']")] // firefox
        private IWebElement retirementEligibleChbx;

        [FindsBy(How = How.Id, Using = "Accounting Standard:-dropdown")]
        private IWebElement accountingStandard;

        [FindsBy(How = How.XPath, Using = "//label[@for='Hide No Activity Awards:cb']")]
        private IWebElement hideNoActivityLabel;

        [FindsBy(How = How.Id, Using = "Hide No Activity Awards:cb")]
        private IWebElement hideNoActivityInvisibleChbx;

        [FindsBy(How = How.Id, Using = "Tax Treatment:-dropdown")]
        private IWebElement taxTreatment;

        [FindsBy(How = How.Id, Using = "Transaction Type:-dropdown")]
        private IWebElement transactionType;

        [FindsBy(How = How.XPath, Using = "//label[text()='TWO CLASS METHOD:']/../multiselect")]
        [FindsBy(How = How.Id, Using = "Two Class Method:-dropdown")] // old
        private IWebElement twoClass;

        //CommonEquivalents
        [FindsBy(How = How.Id, Using = "Forfeiture Percentage:txt")]
        private IWebElement forfeiturePercentage;

        [FindsBy(How = How.Id, Using = "Tax Rate (e.g. 35.2):txt")]
        private IWebElement taxRate;

        [FindsBy(How = How.Id, Using = "Hypothetical Market Price:txt")]
        private IWebElement hypotheticalMarketPrice;

        //SaveReportParameters
        [FindsBy(How = How.Id)]
        private IWebElement saveCriteriaBtn;

        [FindsBy(How = How.Id)]
        private IWebElement criteriaid;

        [FindsBy(How = How.Id)]
        private IWebElement criteriaName;

        // Add Report Attributes
        [FindsBy(How = How.Id)]
        private IWebElement isFavorite;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.reportService.report.frequencies']")]
        private IWebElement frequencies;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.reportService.report.audiences']")]
        private IWebElement audiences;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveCategorization()']")]
        private IWebElement saveCategorization;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly string reportCode;
        private readonly string path;

        public ReportLaunchActions Actions { get; }

        public ReportLaunchPage(IWebDriver driver)
            : this(driver, null, null) { }

        public ReportLaunchPage(IWebDriver driver, ILoadableComponent parentPage, string reportCode)
            : base(driver)
        {
            this.reportCode = reportCode;
            this.parentPage = parentPage;
            if (reportCode != null)
            {
                this.path = PATH_START + reportCode;
            }

            this.Actions = new ReportLaunchActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (path != null)
            {
                PathEqual(path);
            }
            else
            {
                PathContains(PATH_START);
            }

            ElementAttached(reportType);
            EnsureSpinnerInactive();

            if (ReportDateRangeToDisplayed && string.IsNullOrWhiteSpace(ReportDateRangeToAsString))
            {
                UnableToLoadMessage = "[ReportLaunchPage] string.IsNullOrWhiteSpace(ReportDateRangeToAsString)";
                return false;
            }

            // Dismiss the "Interactive Reporting Down" modal dialog.
            //driver.DismissPendoMessages();

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && path != null)
            {
                parentPage.Load();
                driver.Open(path);
            }
        }

        public string ReportCode => ReportCodeRegex.Match(driver.Url).Value;

        public CheckboxElement IsSummary => new CheckboxElement(isSummary);

        public CheckboxElement IsFavorite => new CheckboxElement(isFavorite);

        public ReportLaunchPage SelectReportType(string value)
        {
            reportType.Set(value);
            return this;
        }

        public ReportLaunchPage EnterPriceRange(string value)
        {
            priceRange.Set(value);
            return this;
        }

        public string ReportTitle => reportTitle.Value();

        public ReportLaunchPage SelectReportType(ReportResponseFormat value)
        {
            return SelectReportType(value.GetDescription());
        }

        public ReportLaunchPage SelectParticipantEmploymentInfo(params string[] values)
        {
            return AddReportFilter(ReportFilterFactory.GranteeType(values));
        }

        public ReportLaunchPage SelectCriteriaId(string value)
        {
            criteriaid.Set(value);
            return this;
        }

        public ReportLaunchPage EnterCriteriaName(string value)
        {
            criteriaName.Set(value);
            ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollBy(0,-2000)"); // TODO why?
            return this;
        }

        [Obsolete("Use Reload() and SelectCriteriaId()")]
        public void RefreshPageAndSelectReportCriteria(string criteriaName)
        {
            SaveReportParameters();
            var charsToRemove = new[] { "&", "|", "/" };
            foreach (var c in charsToRemove)
            {
                criteriaName = criteriaName.Replace(c, string.Empty);
            }
            criteriaName = Regex.Replace(criteriaName, @"\s+", " ");
            driver.Navigate().Refresh();
            Load();
            SelectCriteriaId(criteriaName.ToLower().Trim());
        }

        [Obsolete]
        public void FillMandatoryFields(string criteriaName, ReportResponseFormat? reportType, string reportFrom, string reportTo, string reportPeriodType, bool? isSummary)
        {
            driver.WaitForDiabloSpinner();
            if (reportType != null)
            {
                SelectReportType((ReportResponseFormat)reportType);
            }

            if (criteriaName != null)
            {
                EnterCriteriaName(criteriaName);
            }

            if (reportFrom != null)
            {
                EnterReportFromDate(reportFrom);
            }

            if (reportTo != null)
            {
                EnterReportToDate(reportTo);
            }

            if (reportPeriodType != null)
            {
                SelectPeriod(reportPeriodType);
            }

            if (isSummary != null)
            {
                IsSummary.SetSelect((bool)isSummary);
            }
        }

        public bool ReportDateRangeToDisplayed => reportDateRangeTo.IsDisplayed();

        public string ReportDateRangeFromAsString => reportDateRangeFrom.Value();
        public DateTime ReportDateRangeFrom => DiabloHelper.ParseDate(ReportDateRangeFromAsString);
        public string ReportDateRangeToAsString => reportDateRangeTo.Value();
        public DateTime ReportDateRangeTo => DiabloHelper.ParseDate(ReportDateRangeToAsString);


        public string AwardDateRangeToAsString => awardDateRangeTo.Value();
        public DateTime AwardDateRangeTo => DiabloHelper.ParseDate(AwardDateRangeToAsString);
        public string AwardDateRangeFromAsString => awardDateRangeFrom.Value();
        public DateTime AwardDateRangeFrom => DiabloHelper.ParseDate(AwardDateRangeFromAsString);

        public IList<string> FiscalPeriodsFromOptions => new SelectElement(fiscalPeriods).Options.Select(e => e.Text).ToList();
        public IList<string> FiscalPeriodsToOptions => new SelectElement(fiscalPeriods2).Options.Select(e => e.Text).ToList();

        public IReadOnlyList<string> Criterias => criteriaid.Values();

        public ReportLaunchPage EnterFiscalPeriodTo(string fiscalPeriodTo)
        {
            fiscalPeriods.WaitDisplayed().Set(fiscalPeriodTo);
            return this;
        }

        public ReportLaunchPage EnterFiscalPeriodFrom(string fiscalPeriodFrom)
        {
            fiscalPeriods2.WaitDisplayed().Set(fiscalPeriodFrom);
            return this;
        }

        public ReportLaunchPage EnterReportToDate(string reportTo)
        {
            reportDateRangeTo.WaitDisplayed().Set(reportTo);
            return this;
        }

        public ReportLaunchPage EnterReportToDate(DateTime value)
        {
            return EnterReportToDate(DiabloHelper.Date(value));
        }

        public ReportLaunchPage EnterReportFromDate(string reportFrom)
        {
            reportDateRangeFrom.WaitDisplayed().Set(reportFrom);
            return this;
        }

        public ReportLaunchPage EnterReportFromDate(DateTime value)
        {
            return EnterReportFromDate(DiabloHelper.Date(value));
        }

        public ReportLaunchPage EnterAwardToDate(string value)
        {
            awardDateRangeTo.Set(value);
            return this;
        }

        public ReportLaunchPage EnterAwardToDate(DateTime value)
        {
            return EnterAwardToDate(DiabloHelper.Date(value));
        }

        public ReportLaunchPage EnterAwardFromDate(string value)
        {
            awardDateRangeFrom.Set(value);
            return this;
        }

        public ReportLaunchPage EnterAwardFromDate(DateTime value)
        {
            return EnterAwardFromDate(DiabloHelper.Date(value));
        }

        public ReportLaunchPage SelectPeriod(string reportPeriodType)
        {
            reportPeriod.Set(reportPeriodType);
            return this;
        }

        public ReportLaunchPage SelectPeriod(FiscalPeriodFrequency reportPeriodType)
        {
            return SelectPeriod(reportPeriodType.GetDescription());
        }

        [Obsolete]
        /// <summary>
        /// Note: when verify value - use .ToString("%d") formatting
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public ReportLaunchPage SetAwardDatesRange(string from, string to)
        {
            if (from != null)
            {
                awardDateRangeFrom.Set(from);
            }

            if (to != null)
            {
                awardDateRangeTo.Set(to);
            }

            return this;
        }

        public string ReportPeriodType
        {
            get { return reportPeriod.Value(); }
        }

        public ReportLaunchPage SelectSecurity(string value)
        {
            securityDropdown.Set(value);
            return this;
        }

        public ReportsDataFilter OpenGrantNumberFilter()
        {
            grantNumberPlusButton.Click();
            return new ReportsDataFilter(driver).Load();
        }

        public ReportLaunchPage AddGrantNumberToFilter(string search)
        {
            var filter = OpenGrantNumberFilter();
            filter.FilterByCriteria(search);
            return this;
        }

        public ReportLaunchPage AddParticipantToFilter(string search)
        {
            participantPlusButton.ClickOnceReady();
            var filter = new ReportsDataFilter(driver).Load();
            filter.FilterByCriteria(search);
            return this;
        }

        [Obsolete]
        public void FillMultiselectionCollection(Dictionary<string, string> values)
        {
            driver.WaitForDiabloSpinner();
            foreach (var item in values)
            {
                SelectOptionInMultiselectionContainer(item.Value, item.Key);
            }
        }

        private ReportLaunchPage ClickSaveReportParameters()
        {
            saveCriteriaBtn.Click();
            return this;
        }

        public Alert SaveReportParameters()
        {
            ClickSaveReportParameters();
            return new Alert(driver).ExpectingSucccess().Load();
        }

        [Obsolete]
        private IWebElement GetTargetMultiselectionGroup(string columnName, bool categorization = false)
        {
            var list = MultiselectGroupControl;
            if (categorization)
            {
                list = MultiselectCategorizationControl;
            }

            foreach (var variable in list.ToList())
            {
                try
                {
                    var tempElement = variable.FindElement(By.XPath($".//label[contains(@class, 'control-label') and normalize-space(text())='{columnName}']"));
                    return variable;
                }
                catch (NoSuchElementException) { }
            }
            throw new NoSuchElementException();
        }

        [Obsolete]
        public string ReturnSelectedValueForMultiselect(string columnName, bool categorization = false)
        {
            var container = GetTargetMultiselectionGroup(columnName, categorization);
            var elemToClick = container.FindElement(By.XPath(".//span[contains(@class, 'pull-left') and @ng-bind='header']"));
            return elemToClick.Text;
        }

        [Obsolete]
        private void SelectOptionInMultiselectionContainer(string filterData, string columnName, bool categorization = false)
        {
            var container = GetTargetMultiselectionGroup(columnName, categorization);
            container.FindElement(By.XPath(".//span[contains(@class, 'pull-left') and @ng-bind='header']")).ClickOnceReady();

            if (filterData == null)
            {
                var uncheckAll = container.FindElement(By.XPath(".//button[@ng-click='uncheckAll()']"));
                uncheckAll.ClickOnceReady();
            }
            else
            {
                var columnOptions = container.FindElements(By.XPath(".//multiselect/div/ul/li/a/span"));
                foreach (var option in columnOptions)
                {
                    if (option.Text == filterData)
                    {
                        if (option.FindElement(By.XPath(".//preceding::i[1]")).GetAttribute("class").Contains("none"))
                        {
                            option.ClickOnceReady();
                        }

                        break;
                    }
                }
            }
            ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollBy(0,-1000)");
            formHeader.Click();
        }

        private ReportFilter BuildReportFilter(IWebElement element, bool withValues)
        {
            var reportFilter = new ReportFilter();

            var filterTypeElement = element.FindElement(By.CssSelector("div[ng-if^='filter.filterType']"));
            var filterTypeRegex = new Regex(@"(?<=filter.filterType === ')([a-zA-Z]+)(?=')", RegexOptions.Compiled | RegexOptions.Singleline);
            reportFilter.FilterType = filterTypeRegex.Match(filterTypeElement.GetAttribute("ng-if")).Value.GetValueFromDescription<FilterType>();

            switch (reportFilter.FilterType)
            {
                case FilterType.Checkbox:
                    reportFilter.FilterName = element.FindElement(By.CssSelector("label")).GetAttribute("for");
                    if (withValues)
                    {
                        reportFilter.ReportFilterItems.Add(new ReportFilterItem() { IsSelected = element.FindElement(By.CssSelector("input")).Selected });
                    }
                    break;
                case FilterType.CheckboxDropDown:
                case FilterType.RadioList:
                    reportFilter.FilterName = element.FindElement(By.CssSelector("label")).Value();
                    if (withValues)
                    {
                        var selectedOptions = new MultiSelectPopup(element.FindElement(By.CssSelector("multiselect"))).Load().SelectedOptions;
                        reportFilter.ReportFilterItems.AddRange(selectedOptions.Select(s => new ReportFilterItem() { Value = s }));
                    }
                    break;
                case FilterType.DateRange:
                    reportFilter.FilterName = element.FindElement(By.CssSelector("label")).Value();
                    if (withValues)
                    {
                        var inputElements = element.FindElements(By.CssSelector("input"));
                        reportFilter.ReportFilterItems.AddRange(inputElements.Select(e => new ReportFilterItem() { Value = e.Value() }));
                    }
                    break;
                case FilterType.DropDown:
                    reportFilter.FilterName = element.FindElement(By.CssSelector("filter-dropdown")).GetAttribute("filter-name");
                    if (withValues)
                    {
                        var selectElement = element.FindElement(By.CssSelector("select"));
                        reportFilter.ReportFilterItems.Add(new ReportFilterItem() { Value = selectElement.Value() });
                    }
                    break;
                case FilterType.SearchAndAdd:
                    var searchAndAddElement = element.FindElement(By.CssSelector("search-and-add"));
                    reportFilter.FilterName = searchAndAddElement.GetAttribute("input-name");
                    reportFilter.GridHeader = searchAndAddElement.GetAttribute("grid-headers");
                    if (withValues)
                    {
                        searchAndAddElement.ScrollIntoView(false).Click();
                        var modal = new ReportsDataFilter(driver).Load();
                        var column = modal.Grid.GetColumn(0);
                        reportFilter.ReportFilterItems.AddRange(column.Select(s => new ReportFilterItem() { Value = s }));
                        modal.Dispose();
                    }
                    break;
                case FilterType.Text:
                    var inputElement = element.FindElement(By.CssSelector("input"));
                    reportFilter.FilterName = inputElement.GetAttribute("name");
                    if (withValues)
                    {
                        reportFilter.ReportFilterItems.Add(new ReportFilterItem() { Value = inputElement.Value() });
                    }
                    break;
                default:
                    throw new InvalidOperationException();
            }

            return reportFilter;
        }

        public ReportFilter GetReportFilter(string filterName)
        {
            var locator = By.XPath($"//div[@ng-repeat='(i,filter) in ctrl.reportService.reportFilterObj.filters track by filter.filterName' and (.//label[@for='{filterName}'] or .//*[@filter-name='{filterName}' or .//label[text()='{filterName.ToUpper()}']])]");
            var element = driver.FindElement(locator);
            return BuildReportFilter(element, true);
        }

        public ReportFilterGraph GetReportFilterGraph(bool withValues)
        {
            var result = new ReportFilterGraph
            {
                IsSummary = IsSummary.Selected,
                ReportCode = ReportCode,
            };
            result.Filters = reportFilters.Select(e => BuildReportFilter(e, withValues)).ToList();
            return result;
        }

        public ReportLaunchPage SetReportFilterGraph(ReportFilterGraph ReportFilterGraph)
        {
            ReportFilterGraph.Filters.ForEach(x => AddReportFilter(x));
            IsSummary.SetSelect(ReportFilterGraph.IsSummary);
            return this;
        }

        public ReportLaunchPage AddReportFilter(ReportFilter reportFilter)
        {
            var values = reportFilter.ReportFilterItems.Select(x => x.Value);

            switch (reportFilter.FilterType)
            {
                case FilterType.DropDown:
                case FilterType.Text:
                    var input = driver.FindElement(By.Name(reportFilter.FilterName));
                    input.Set(values.Single());
                    break;
                case FilterType.RadioList:
                case FilterType.CheckboxDropDown:
                    var element = driver.FindElement(By.XPath($"//*[text()='{reportFilter.FilterName.ToUpper()}']/../multiselect"));
                    new MultiSelectPopup(element).Load().SelectByText(values.ToArray());
                    break;
                case FilterType.DateRange:
                    driver.FindElement(By.Id($"DateRangeFrom-{reportFilter.FilterCode}")).Set(values.First());
                    driver.FindElement(By.Id($"DateRangeTo-{reportFilter.FilterCode}")).Set(values.Skip(1).First());
                    break;
                case FilterType.SearchAndAdd:
                    driver.FindElement(By.CssSelector($"search-and-add[input-id='{reportFilter.FilterName}']")).ScrollToCenter().Click();
                    var modal = new ReportsDataFilter(driver).Load();

                    if (reportFilter.GridHeader == "NAME (PARTICIPANT ID)")
                    {
                        foreach (var value in values)
                        {
                            modal.Search(value);
                            int selected = 0;
                            for (int i = 0; i < modal.Grid.Count; i++)
                            {
                                if (modal.Grid.GetRow(i)[reportFilter.GridHeader].StartsWith($"{value}, ", true, CultureInfo.CurrentCulture))
                                {
                                    modal.Grid.SelectRow(i);
                                    selected++;
                                }
                            }
                            if (selected == 0)
                            {
                                throw new EquityHolderNotFoundException($"Participant name not found: {value}");
                            }
                        }
                    }
                    else
                    {
                        modal.AddItems(values);
                    }

                    modal.Ok();
                    break;
            }

            return this;
        }

        public ReportLaunchPage SelectEsppPlan(params string[] values)
        {
            return AddReportFilter(ReportFilterFactory.EsppPlanName(values));
        }

        public ReportLaunchPage SelectPlan(params string[] values)
        {
            return AddReportFilter(ReportFilterFactory.PlanName(values));
        }

        public ReportLaunchPage SelectGrantType(params string[] values)
        {
            return AddReportFilter(ReportFilterFactory.AwardType(values));
        }

        public ReportLaunchPage SelectGrantType(params AwardType[] values)
        {
            return AddReportFilter(ReportFilterFactory.AwardType(values));
        }

        public ReportLaunchPage SelectTaxEntity(params string[] values)
        {
            return AddReportFilter(ReportFilterFactory.TaxEntity(values));
        }

        public CheckboxElement IncludeGrantsBox => new CheckboxElement(incudeGrants);

        public string EquityHolderId => equityHolderId.Value();

        // The Participant Status field can be either a simple drop-down or a checkbox list, depending on the report.
        public ReportLaunchPage SelectParticipantStatusInRadioList(string value)
        {
            return AddReportFilter(ReportFilterFactory.EmployeeStatus(value, true));
        }

        public ReportLaunchPage SelectParticipantStatusInDropDown(string value)
        {
            return AddReportFilter(ReportFilterFactory.EmployeeStatus(value, false));
        }

        public ReportLaunchPage SelectParticipantStatusInRadioList(EquityHolderStatus value)
        {
            return SelectParticipantStatusInRadioList(value.GetDescription());
        }

        public ReportLaunchPage SelectParticipantStatusInDropDown(EquityHolderStatus value)
        {
            return SelectParticipantStatusInDropDown(value.GetDescription());
        }

        public CheckboxElement RetirementEligibleAwardsOnly => new CheckboxElement(retirementEligibleChbx);

        public void SelectAccountingStandard(AccStandard value)
        {
            accountingStandard.Set(value.ToString());
        }

        [Obsolete("Use HideNoActivityChbx prop")]
        public void SetHideNoActivityChbx(bool value)
        {
            var currentState = hideNoActivityInvisibleChbx.Selected;
            if (currentState != value)
            {
                hideNoActivityLabel.ClickOnceReady();
            }
        }

        public void SelectTaxTreatmentStatus(string value)
        {
            taxTreatment.Set(value);
        }

        public void SelectTransactionType(string value)
        {
            transactionType.Set(value);
        }

        public ReportLaunchPage SelectTwoClass(string value)
        {
            return AddReportFilter(ReportFilterFactory.TwoClass(value));
        }

        public void SetValuesForCommonEquivalents(string forfeiturePercentage, string taxRate, string hypotheticalMarketPrice)
        {
            this.forfeiturePercentage.Set(forfeiturePercentage);
            this.taxRate.Set(taxRate);
            this.hypotheticalMarketPrice.Set(hypotheticalMarketPrice);
        }

        public MultiSelectPopup Frequencies => new MultiSelectPopup(frequencies);
        public MultiSelectPopup Audiences => new MultiSelectPopup(audiences);

        public Alert SaveCategorization()
        {
            saveCategorization.Click();
            Alert.WaitSpinning(driver);
            return new Alert(driver).ExpectingSucccess().Load();
        }

        public Alert SaveCategorization(bool favorite, string frequency, string audience)
        {
            IsFavorite.SetSelect(favorite);
            Frequencies.Load().UncheckAll().SelectByText(frequency);
            Audiences.Load().UncheckAll().SelectByText(audience);
            return SaveCategorization();
        }

        /// <summary>
        /// EQUITYHOLDER ID:
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ReportLaunchPage EnterEquityHolder(string value)
        {
            equityHolderId.Set(value);
            return this;
        }

        public string ReportType => reportType.Value();
        public ReportResponseFormat ReportTypeAsEnum => ReportType.GetValueFromDescription<ReportResponseFormat>();
        public string GrantNumberInput => grantNumberInput.Value();
        public string ParticipantInput => participantInput.Value();
        public string TransactionType => transactionType.Value();
        public string AccountingStandard => accountingStandard.Value();
        public string TwoClass => twoClass.Value();
        public string ParticipantStatus => ReturnSelectedValueForMultiselect(ReportLaunchMultiFields.ParticipantStatus);
        public string TaxTreatment => taxTreatment.Value();
        public CheckboxElement HideNoActivityChbx => new CheckboxElement(hideNoActivityInvisibleChbx);
        public string ForfeiturePercentage => forfeiturePercentage.Value();
        public string TaxRate => taxRate.Value();
        public string HypotheticalMarketPrice => hypotheticalMarketPrice.Value();
    }
}
