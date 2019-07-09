using EM.Tests.UI.Model.Components;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Support.Extensions;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static System.Math;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public class UiGrid : BaseEmPage<UiGrid>, IWrapsElement
    {
        public enum SortMode
        {
            [Description("none")]
            None,
            [Description("ascending")]
            Ascending,
            [Description("descending")]
            Descending
        }

        #region Elements
#pragma warning disable 649

        // [FindsBy(How = How.XPath, Using = "//*[@ng-model='vm.filterPicker']")]
        // private IWebElement filterPicker;

        // Must use XPath because InitElements called on gridContainer
        [FindsBy(How = How.XPath, Using = "//*[@date-model='vm.currentSelectedDate']//input")]
        private IWebElement currentSelectedDate;

        // Select All Checkbox
        [FindsBy(How = How.CssSelector, Using = "div[ng-click='headerButtonClick($event)']")]
        private IWebElement selectAllCheckbox;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='selectButtonClick(row, $event)']")]
        private IList<IWebElement> selectCheckboxes;

        [FindsBy(How = How.XPath, Using = "//*[@ng-click='vm.showCustomColumns()']")]
        private IWebElement showCustomColumns;

        // Headers and input filters can be created and deleted from DOM 
        // when the grid is scrolled horizontally. That's why we need to 
        // retrieve the list of elements every time they are accessed 
        // (instead of initializing them only once in the constructor).

        // Labels above the filter inputs
        private readonly By headerLabelElementsBy = By.ClassName("ui-grid-header-cell-label");
        private IList<IWebElement> HeaderLabelElements => gridContainer.FindElements(headerLabelElementsBy);

        // All input elements inside the grid filter
        private readonly By filterInputElementsBy = By.XPath("//*[contains(@class, 'ui-grid-header')]//input");
        private IList<IWebElement> FilterInputElements => gridContainer.FindElements(filterInputElementsBy);

#pragma warning restore 649
        #endregion

        private readonly IWebElement gridContainer;
        private TimeSpan filterTimeout = TimeSpan.FromSeconds(30);

        private IWebElement ViewportElement => gridContainer.FindElement(By.CssSelector("[ui-grid] [ui-grid-render-container]:not(.left) [ui-grid-viewport]"));

        public UiGrid(IWebDriver driver, IWebElement searchContext)
            : base(driver, searchContext)
        {
            this.gridContainer = searchContext;
        }

        protected override void ExecuteLoad()
        {
            // no-op
        }

        protected override bool EvaluateLoadedStatus()
        {
            /*
            // selectAllCheckbox does not appear on all grid
            if (!selectAllCheckbox.IsDisplayed())
            {
                UnableToLoadMessage = "[UiGrid] selectAllCheckbox is not visible";
                return false;
            }
            */

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[UiGrid] Spinner is displayed";
                return false;
            }

            var waitForInitializationScript = @"
                var returnCallback = arguments[1];
                if (!window.$) {
                    returnCallback(false);
                    return;
                }
                var ctrl = $(arguments[0]);
                if (!ctrl || !ctrl.scope) {
                    returnCallback(false);
                    return;
                }
                var scope = ctrl.scope();
                if (!scope) {
                    returnCallback(false);
                    return;
                }
	            var grid = scope.grid || scope.gridApi.grid;
                if (!scope) {
                    returnCallback(false);
                    return;
                }

                if (grid.getVisibleRowCount() > 0) {
                    for (var i = 1; i < grid.columns.length; i++) {
                        var column = grid.columns[i];
                        var isMultiSelect = 
                            column.colDef.type == 'string' && 
                            column.colDef.filter && column.colDef.filter.type == 'select' && 
                            !('editDropdownOptionsArray' in column.colDef) && 
                            !(column.colDef.filter.selectOptions && column.colDef.filter.selectOptions.length > 0 && !('id' in column.colDef.filter.selectOptions[0]));
                        if (isMultiSelect && !column.colDef.filter.selectOptions) {
                            returnCallback(false);
                            return;
                        }
                    }
                }

                while (scope.$parent && !scope.vm)
                    scope = scope.$parent;
                if (scope.vm && scope.vm.serverfilterpromise) {
                    scope.vm.serverfilterpromise.finally(function() {
                        returnCallback(true);
                    });
                }
                else {
                    returnCallback(true);
                }
            ";

            var executor = (IJavaScriptExecutor)driver;
            bool isInitialized = (bool)executor.ExecuteAsyncScript(waitForInitializationScript, gridContainer.Unwrap());
            if (!isInitialized)
            {
                UnableToLoadMessage = "[UiGrid] is not initialized";
                return false;
            }

            return true;
        }

        public TimeSpan FilterTimeout
        {
            get { return filterTimeout; }
            set { filterTimeout = value; }
        }

        /// <summary>
        /// Open the <see cref="CustomizeColumnsModal"/> by clicking on the column chooser icon
        /// </summary>
        /// <returns>Opened modal</returns>
        public CustomizeColumnsModal CustomizeColumns()
        {
            // Cannot click directly on the element because it's overlapped with another one
            // showCustomColumns.Click();

            // Use actions to click on lower right corner of the element
            showCustomColumns.Click(-1, -1);
            return new CustomizeColumnsModal(driver).Load();
        }

        public UiGrid ScrollToCenter()
        {
            var script = @"
                var boundingRect = arguments[0].getBoundingClientRect();
                var scrollShift = Math.min(boundingRect.top, (boundingRect.top + boundingRect.bottom - window.innerHeight) * 0.5);
                window.scrollTo(0, scrollShift + window.pageYOffset);
            ";
            gridContainer.GetDriver().ExecuteJavaScript(script, gridContainer.Unwrap());
            return this;
        }

        public string CurrentSelectedDate => currentSelectedDate.Value();
        public DateTime CurrentSelectedDateAsDateTime => DiabloHelper.ParseDate(CurrentSelectedDate);
        public UiGrid EnterCurrentSelectedDate(string value)
        {
            new WebDriverWait(driver, TimeSpan.FromSeconds(15)).Until(d =>
                currentSelectedDate.IsEnabled()
            );

            currentSelectedDate.Click();
            currentSelectedDate.SendKeys(value);

            currentSelectedDate.SendKeys(Keys.Tab);
            driver.WaitForDiabloSpinner();
            return new UiGrid(driver, gridContainer).Load();
        }

        public UiGrid EnterCurrentSelectedDate(DateTime value)
        {
            return EnterCurrentSelectedDate(DiabloHelper.Date(value));
        }

        private IWebElement GetColumnHeader(string columnName)
        {
            try
            {
                var xpath = $".//*[@role='columnheader']//*[contains(@class, 'ui-grid-header-cell-label') and normalize-space()='{columnName}']";
                return gridContainer.FindElement(By.XPath(xpath));
            }
            catch (System.Reflection.TargetInvocationException e) when (e.InnerException is NoSuchElementException)
            {
                throw new InvalidOperationException($"No such column: header = '{columnName}'", e);
            }
        }

        public void SortBy(string column, SortMode mode)
        {
            log.Debug($"UiGrid.SortBy({column}, {mode})");
            var elem = GetColumnHeader(column);
            for (var i = 0; i < Enum.GetNames(typeof(SortMode)).Length; i++)
            {
                if (GetSortMode(column).Equals(mode)) return;
                elem.ClickOnceReady();
                DiabloHelper.WaitForUniversalSpinner(driver, 2, 60);
            }

            throw new InvalidOperationException();
        }

        public SortMode GetSortMode(string columnName)
        {

            var xpath = $".//*[@role='columnheader' and .//*[normalize-space()='{columnName}']]";
            IWebElement elem;
            try
            {
                elem = gridContainer.FindElement(By.XPath(xpath));
            }
            catch (System.Reflection.TargetInvocationException e) when (e.InnerException is NoSuchElementException)
            {
                throw new InvalidOperationException($"No such column: header = '{columnName}'", e);
            }
            return elem.GetAttribute("aria-sort").GetValueFromDescription<SortMode>();
        }

        /// <summary>
        /// Reset grid filters to display all items
        /// </summary>
        public void FilterReset()
        {
            log.Debug("UiGrid.FilterReset()");
            log.Debug($"Number of rows before clearing filters: {Count}");
            var script = @"
                try {
                    var scope = $(arguments[0]).scope();
                    var grid = scope.grid || scope.gridApi.grid;
                    scope.$apply(function() {
                        grid.clearAllFilters();
                    });
	            }
	            catch(e) {
	                if (e.message)
	                    return e.message;
	                else if (e.toString)
	                    return e.toString();
	                else
	                    return '';
	            }
                return null;
            ";

            string error = driver.ExecuteJavaScript<string>(script, gridContainer.Unwrap());
            log.Debug("UiGrid.FilterReset executed the script");
            if (error != null)
            {
                throw new InvalidOperationException(error);
            }

            WaitForFilterRefresh();
            log.Debug($"Number of rows after clearing filters: {Count}");
            LogRowData();
        }

        /// <summary>
        /// Clear all inputs in grid filter. Consider using FilterReset method when posible.
        /// </summary>
        /// <returns></returns>
        public void FilterClear()
        {
            log.Debug("UiGrid.FilterClear()");
            // Clear all input elements
            foreach (var input in FilterInputElements)
            {
                if (input.IsDisplayed()) input.Clear();
            }

            // Clear all multiselect elements
            var script = "$('[ng-click=\"uncheckAll()\"]').click();$('.ui-grid-filter-select').val($('#target option:first').val());";
            // var script = "$('[ng-click=\"uncheckAll()\"]').click();$('.ui-grid-filter-select').val($('#target option:first').val());$('.ui-grid-filter-input').val('')";
            ((IJavaScriptExecutor)driver).ExecuteScript(script);
            DiabloHelper.WaitForUniversalSpinner(driver);
        }

        /// <summary>
        /// All input elements inside the grid filter, including multiselect elements
        /// </summary>
        public IList<IWebElement> GetFilterInputs(string columnName)
        {
            columnName = columnName.ToLower();
            try
            {
                var xpath = $".//*[@role='columnheader' and .//*[translate(normalize-space(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz')='{columnName}']]//*[(self::input or self::select or self::multiselect) and substring(@ng-model, string-length(@ng-model)-4)='.term']";
                return gridContainer.FindElements(By.XPath(xpath)).Where(e => e.Displayed).ToList();
            }
            catch (System.Reflection.TargetInvocationException e) when (e.InnerException is NoSuchElementException)
            {
                throw new InvalidOperationException($"No such column: header = '{columnName}'", e);
            }
        }

        public void UncheckAll(string columnName)
        {
            var element = GetFilterInputs(columnName).FirstOrDefault();
            if (element == null) throw new InvalidOperationException("No such column: " + columnName);
            new MultiSelectPopup(element).Load().UncheckAll();
        }

        public MultiSelectPopup GetFilter(string columnName)
        {
            var element = GetFilterInputs(columnName).FirstOrDefault(e => e.TagName.Equals("multiselect"));
            if (element == null) throw new IndexOutOfRangeException("No such multiselect: " + columnName);
            return new MultiSelectPopup(element).Load();
        }

        public MultiSelectPopup GetFilter(Enum column)
        {
            return GetFilter(column.GetDescription());
        }

        // TODO Bug 26543: UX - Grid Filter - A lot of extra nodes are being added to DOM every time when a symbol is entered into any filter input

        /// <summary>
        /// Enter text into given field or select by text and wait until the filtered results are displayed
        /// </summary>
        /// <param name="columnName">Header above the filter input</param>
        /// <param name="values">filter input, select or multiselect text</param>
        /// <returns></returns>
        public void FilterBySendingKeys(string columnName, params string[] values)
        {
            log.Debug($"UiGrid.FilterBySendingKeys({columnName}, {string.Join(",", values)})");

            // select input and dropdowns
            var elements = GetFilterInputs(columnName);

            // throw if no such column
            if (elements.Count == 0)
            {
                throw new InvalidOperationException("No such column: " + columnName);
            }

            DiabloHelper.WaitForUniversalSpinner(driver, 1);

            // single input
            if (elements.Count == 1)
            {
                var element = elements[0];
                switch (element.TagName)
                {
                    case "input":
                        var currentValue = element.Value();
                        log.Debug("UiGrid.FilterBy currentValue = " + currentValue);
                        if (currentValue.Equals(values[0]))
                            return;

                        element.Set(values[0]);
                        WaitValuesInColumn(columnName, values[0]);
                        break;
                    case "select":
                        new SelectElement(element).SelectByText(values[0]);
                        WaitValuesInColumn(columnName, values[0]);
                        break;
                    case "multiselect":
                        element.ClickOnceReady();
                        new MultiSelectPopup(element).SelectByText(values);
                        WaitValuesInColumn(columnName, values);
                        break;
                    default:
                        throw new UnexpectedTagNameException("input, select or multiselect", element.TagName);
                }
                return;
            }

            // handle multiple inputs (like dates range)
            if (elements.Count > 1)
            {
                for (var i = 0; i < Math.Min(values.Length, elements.Count); i++)
                {
                    elements[i].Set(values[i]);
                    DiabloHelper.WaitForUniversalSpinner(driver);
                }
            }

            DiabloHelper.WaitForUniversalSpinner(driver);
            // if dates range, wait for values to be displayed
            DateTime date0;
            DateTime date1;
            if (elements.Count == 2 && values.Length == 2 &&
                DiabloHelper.TryParseDate(values[0], out date0) &&
                DiabloHelper.TryParseDate(values[1], out date1))
            {
                var wait = new WebDriverWait(driver, filterTimeout)
                {
                    Message = $"Filter by {columnName} = {values[0]} / {values[1]}"
                };
                wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
                wait.Until(d =>
                {
                    return !DiabloHelper.IsSpinnerDisplayed(d) && GetColumn(columnName).All(s =>
                    {
                        var date = DiabloHelper.ParseDate(s);
                        return date >= date0 && date <= date1;
                    });
                });
            }
        }

        /// <summary>
        /// Change the filtering conditions in multiple columns and wait until the filtered results are displayed
        /// </summary>
        /// <param name="columnNameToFilter">
        /// A dictionary that maps column names to filter conditions. 
        /// The key in the dictionary is the column header displayed to the user (not the internal name of the field).
        /// The value in the dictionary is an array of strings that is treated in different ways depending on the filter type.
        ///     - If the filter is a simple input field, the array must have exactly one element.
        ///     - If the filter is a date range, the array must have exactly two elements.
        ///     - If the filter is a multiselect popup, each of the array elements will be selected in the multiselect list.
        /// </param>
        /// <param name="clearOtherColumnFilters">
        /// Whether to clear the filters not present in columnNameToFilter. 
        /// If set to false, such filters will remain unchanged.
        /// </param>
        private void ChangeFilter(IDictionary<string, string[]> columnNameToFilter, bool clearOtherColumnFilters)
        {
            log.Debug("UiGrid.FilterBy");
            log.Debug("    " + string.Join("; ", columnNameToFilter.Select(column => column.Key + " = [" + string.Join(", ", column.Value) + "]")));
            log.Debug($"    clearOtherColumnFilters = {clearOtherColumnFilters}");
            log.Debug($"Number of rows before applying filters: {Count}");
            LogRowData();

            if (clearOtherColumnFilters)
            {
                FilterReset();
            }

            // The script returns null if executed successfully or an error message otherwise.
            var script = @"
	            var scope = $(arguments[0]).scope();
	            var columnNameToFilterTerms = arguments[1];
                return scope.$apply(function() {
	                try {
	                    var grid = scope.grid || scope.gridApi.grid;
	                    function setMultiselectFilter(filters, filterTerms) {
	                        filters[0].term = filterTerms.map(function(term) { return {id: term, value: term}; });
	                    }
	                    function setTextFilter(filters, filterTerms) {
	                        for (var i = 0; i < filterTerms.length; ++i) {
	                            filters[i].term = filterTerms[i];
	                        }
	                    }
	                    function setFilter(column, filterTerms) {
                            var isMultiSelect = 
                                column.colDef.type == 'string' && 
                                column.colDef.filter && column.colDef.filter.type == 'select' && 
                                !('editDropdownOptionsArray' in column.colDef) && 
                                !(column.colDef.filter.selectOptions && column.colDef.filter.selectOptions.length > 0 && !('id' in column.colDef.filter.selectOptions[0]));
	                        if (isMultiSelect) {
                                var selectOptions = column.colDef.filter.selectOptions;
	                            for (var i = 0; i < filterTerms.length; ++i) {
	                                var term = filterTerms[i];
                                    if(!selectOptions || !selectOptions.some(function(x) {return x.value != undefined && x.value.toLowerCase() == term.toLowerCase();})) {
	                                    throw new Error('Invalid filter term: \'' + term +'\'');
                                    }
	                            }
	                            setMultiselectFilter(column.filters, filterTerms);
	                        }
	                        else if (column.filters.length == filterTerms.length) {
	                            setTextFilter(column.filters, filterTerms);
	                        }
	                        else {
	                            throw new Error('The number of filter terms doesn\'t match the number of column filters');
	                        }
	                    }
	                    Object.keys(columnNameToFilterTerms).forEach(function(columnName) {
	                        var column = grid.columns.filter(function(column) {return column.displayName == columnName;})[0];
	                        if(column === undefined)
	                            throw new Error('Invalid column name: \'' + columnName +'\'');
	                        setFilter(column, columnNameToFilterTerms[columnName]);
	                    });        
	                }
	                catch(e) {
	                    if (e.message)
	                        return e.message;
	                    else if (e.toString)
	                        return e.toString();
	                    else
	                        return '';
	                }
                    return null;
				});
            ";

            //gridContainer.ExecuteJavaScript(script, columnNameToFilter, clearOtherColumnFilters);
            string error = driver.ExecuteJavaScript<string>(script, gridContainer.Unwrap(), columnNameToFilter);
            log.Debug("UiGrid.FilterBy executed the script");
            if (error != null)
            {
                throw new InvalidOperationException(error);
            }

            WaitForFilterRefresh();
            log.Debug($"Number of rows after applying filters: {Count}");
            LogRowData();
        }

        public void FilterBy(IDictionary<string, string[]> columnNameToFilter)
        {
            ChangeFilter(columnNameToFilter, false);
        }

        public void FilterBy(string columnName, params string[] filter)
        {
            FilterBy(new Dictionary<string, string[]> { { columnName, filter } });
        }

        public void FilterReset(IDictionary<string, string[]> columnNameToFilter)
        {
            ChangeFilter(columnNameToFilter, true);
        }

        public void FilterReset(string columnName, params string[] filter)
        {
            FilterReset(new Dictionary<string, string[]> { { columnName, filter } });
        }

        public bool IsFilterEmpty(string columnName)
        {
            return !GetFilterSelectedOptions(columnName).Any();
        }

        public bool IsFilterDisplayed(string columnName)
        {
            try
            {
                GetFilter(columnName);
                return true;
            }
            catch (IndexOutOfRangeException)
            {
                return false;
            }
        }

        public IEnumerable<string> GetFilterSelectedOptions(string columnName)
        {
            var elements = GetFilterInputs(columnName);
            foreach (var element in elements)
            {
                switch (element.TagName)
                {
                    case "input":
                        string value = element.Value();
                        if (value == "")
                            return new string[] { };
                        else
                            return new string[] { value };
                    case "select":
                        return new SelectElement(element).AllSelectedOptions.Select(e => e.Value());
                    case "multiselect":
                        return new MultiSelectPopup(element).SelectedOptions;
                    default:
                        throw new UnexpectedTagNameException("input, select or multiselect", element.TagName);
                }
            }
            throw new InvalidOperationException("No such column: " + columnName);
        }

        private void WaitValuesInColumn(string columnName, params string[] substrings)
        {
            DiabloHelper.WaitForUniversalSpinner(driver);

            var wait = new WebDriverWait(driver, filterTimeout)
            {
                Message = $"Filter by {columnName} = {string.Join(", ", substrings)}"
            };
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            wait.Until(d =>
            {
                return !DiabloHelper.IsSpinnerDisplayed(d) && GetColumn(columnName).All(s =>
                {
                    return substrings.Any(v =>
                         s.IndexOf(v, StringComparison.OrdinalIgnoreCase) >= 0 ||
                         s.Replace(",", "").IndexOf(v, StringComparison.OrdinalIgnoreCase) >= 0
                    );
                });
            });
        }

        private void WaitFilteredValues(IDictionary<string, string[]> columnNameToFilter)
        {
            DiabloHelper.WaitForUniversalSpinner(driver);

            var wait = new WebDriverWait(driver, filterTimeout)
            {
                Message = $"Applying grid filters"
            };
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            wait.Until(d =>
            {
                if (DiabloHelper.IsSpinnerDisplayed(d))
                    return false;

                foreach (var item in columnNameToFilter)
                {
                    var columnName = item.Key;
                    var filterStrings = item.Value;

                    DateTime date0 = DateTime.MinValue;
                    DateTime date1 = DateTime.MaxValue;
                    bool isDateColumn = filterStrings.Length == 2 &&
                        DiabloHelper.TryParseDate(filterStrings[0], out date0) &&
                        DiabloHelper.TryParseDate(filterStrings[1], out date1);

                    GetColumn(columnName).All(cellText =>
                    {
                        if (isDateColumn)
                        {
                            var date = DiabloHelper.ParseDate(cellText);
                            return date >= date0 && date <= date1;
                        }
                        else
                        {
                            return filterStrings.Any(filterString =>
                                 cellText.IndexOf(filterString, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 cellText.Replace(",", "").IndexOf(filterString, StringComparison.OrdinalIgnoreCase) >= 0);
                        }
                    });
                }

                return true;
            });
        }

        private void WaitForGridRefreshCanceller()
        {
            var waitForGridRefreshCancellerScript = @"
                try {
                    var returnCallback = arguments[1];
	                var scope = $(arguments[0]).scope();
	                var grid = scope.grid || scope.gridApi.grid;
                    if (grid.gridRefreshCanceller) {
                        grid.gridRefreshCanceller.finally(function() {
                            setTimeout(returnCallback, 0);
                        });
                    }
                    else {
                        returnCallback();
                    }
	            }
	            catch(e) {
	                if (e.message)
	                    returnCallback(e.message);
	                else if (e.toString)
	                    returnCallback(e.toString());
	                else
	                    return returnCallback('');
	            }
            ";

            var executor = (IJavaScriptExecutor)driver;
            object error = executor.ExecuteAsyncScript(waitForGridRefreshCancellerScript, gridContainer.Unwrap());
            log.Debug("UiGrid.WaitForGridRefresh executed the script");
            if (error != null)
            {
                throw new InvalidOperationException((string)error);
            }
        }

        private void WaitForFilterTimeout()
        {
            var waitForFilterTimeoutScript = @"
                try {
                    var returnCallback = arguments[1];
	                var scope = $(arguments[0]).scope();
                    if (scope.filterTimeout) {
                        scope.filterTimeout.finally(function() {
                            setTimeout(returnCallback, 0);
                        });
                    }
                    else {
                        returnCallback();
                    }
	            }
	            catch(e) {
	                if (e.message)
	                    returnCallback(e.message);
	                else if (e.toString)
	                    returnCallback(e.toString());
	                else
	                    return returnCallback('');
	            }
            ";

            var executor = (IJavaScriptExecutor)driver;
            object error = executor.ExecuteAsyncScript(waitForFilterTimeoutScript, gridContainer.Unwrap());
            log.Debug("UiGrid.WaitForFilterTimeout executed the script");
            if (error != null)
            {
                throw new InvalidOperationException((string)error);
            }
        }

        public void WaitForFilterRefresh()
        {
            WaitForFilterTimeout();
            DiabloHelper.WaitForUniversalSpinner(driver, 2, filterTimeout.TotalSeconds);
            WaitForGridRefreshCanceller();
        }

        /// <summary>
        /// Headers of the Grid List
        /// </summary>
        public IList<string> Headers
        {
            get
            {
                var returnedHeaders = GetTextContents(HeaderLabelElements);
                // log.Debug($"Headers ({returnedHeaders.Count}): {string.Join(", ", returnedHeaders)}");
                return returnedHeaders.AsReadOnly();
            }
        }

        public IList<string> HeaderVisibleInViewport => GetTextContents(HeaderLabelElements.Where(e => e.IsVisibleInViewport()));

        /// <summary>
        /// List of all the headers, including those located off-screen and not rendered to the DOM
        /// </summary>
        public IList<string> AllHeaders
        {
            get
            {
                var script = @"
	                var scope = $(arguments[0]).scope();
                    return scope.$apply(function() {
	                    try {
	                        var grid = scope.grid || scope.gridApi.grid;
                            return {headers: grid.columns.filter(x => x.providedCellTemplate != 'ui-grid/selectionRowHeader').map(x => x.displayName)};
	                    }
	                    catch(e) {
	                        if (e.message)
	                            return {error: e.message};
	                        else if (e.toString)
	                            return {error: e.toString()};
	                        else
	                            return {error: ''};
	                    }
				    });
                ";

                var result = driver.ExecuteJavaScript<IDictionary<string, object>>(script, gridContainer.Unwrap());
                log.Debug("UiGrid.AllHeaders executed the script");
                if (result.ContainsKey("error"))
                {
                    throw new InvalidOperationException((string)result["error"]);
                }
                var returnedHeaders = ((IReadOnlyCollection<object>)result["headers"]).OfType<string>().ToList();
                log.Debug($"All headers: {string.Join(", ", returnedHeaders)}");
                return returnedHeaders.AsReadOnly();
            }
        }

        /// <summary>
        /// Get the number of rendered rows in the grid
        /// </summary>
        /// <returns></returns>
        public int Count => GetColumnCellContentElements(0).Count;

        public int CountCheckboxes => selectCheckboxes.Count;

        public void Hover(int columnIndex, int rowIndex)
        {
            var rowElement = GetRowCellContentElements(rowIndex)[columnIndex];
            rowElement.Focus();
        }

        public void Hover(string columnName, int rowIndex)
        {
            var colIndex = ColumnIndex(columnName);
            Hover(colIndex, rowIndex);
        }

        public void HoverHeader(string columnName)
        {
            log.Debug($"UiGrid.HoverHeader({columnName})");
            var elem = GetColumnHeader(columnName);
            elem.Focus();
        }

        public void Set(int columnIndex, int rowIndex, string value)
        {
            log.Debug($"[UiGrid.Set] columnIndex = {columnIndex}; rowIndex = {rowIndex}; value = {value}");
            var rowElement = GetRowCellContentElements(rowIndex)[columnIndex];
            log.Debug($"[UiGrid.Set] Old Value = {GetEditableGridCellValue(rowIndex, columnIndex)}");

            rowElement.Focus();
            var editElement = rowElement.FindElements(By.TagName("a")).FirstOrDefault();
            if (editElement != null)
            {
                log.Debug($"[UiGrid.Set] Double-clicking on editElement");
                rowElement.Click();
                editElement.DoubleClick();
            }
            else
            {
                log.Debug($"[UiGrid.Set] Double-clicking on rowElement");
                rowElement.DoubleClick();
            }

            var editableElementLocator = By.XPath("./../div[2]/form//*[self::input or self::select]");
            var editableElement = rowElement.InvokeOnceReady(e => e.FindElement(editableElementLocator), 7);
            log.Debug($"[UiGrid.Set] editableElement.Value() = {editableElement.Value()}");
            editableElement.Set(value, true);
            editableElement.SendKeys(Keys.Enter);
            Alert.WaitSpinning(driver);

            // Wait until the editable element disappears
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.Until(d =>
            {
                if (Alert.IsSpinningAlertDisplayed(driver))
                {
                    wait.Message = "[UiGrid.Set()] Alert.IsSpinningAlertDisplayed";
                    log.Debug(wait.Message);
                    return false;
                }

                if (gridContainer.FindElements(editableElementLocator).Any())
                {
                    wait.Message = "[UiGrid.Set()] rowElement.FindElements(editableElementLocator).Any()";
                    log.Debug(wait.Message);
                    return false;
                }

                // Make sure that the cell value has been successfully changed
                var newValue = GetEditableGridCellValue(rowIndex, columnIndex);
                log.Debug($"[UiGrid.Set()] expectedValue = {value}; actualValue = {newValue}");
                if (newValue != value)
                {
                    wait.Message = $"[UiGrid.Set()] Failed to change the cell value: RowIndex = {rowIndex}; ColumnIndex = {columnIndex}; ExpectedValue = {value}; ActualValue = {newValue}";
                    return false;
                }
                return true;
            });
        }

        public void Set(int columnIndex, int rowIndex)
        {
            // Find row elements
            var xpath = $".//*[(@role='grid' or @role='presentation') and contains(@class, 'body')]//*[contains(@class, 'ui-grid-row') and position()={rowIndex + 1}]//div[contains(@class, 'checkbox')]";
            var elem = gridContainer.FindElements(By.XPath(xpath)).First();
            elem.Click();
            // find editable sub element
            var elemen = elem.FindElement(By.XPath(".//input[@type='checkbox']"));
            elemen.Click();
            elemen.SendKeys(Keys.Enter);
        }


        public IReadOnlyList<string> GetOptions(string columnName, int rowIndex)
        {
            var colIndex = ColumnIndex(columnName);
            var element = GetRowCellContentElements(rowIndex)[colIndex];
            element.DoubleClick();

            var select = new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => element.FindElement(By.XPath("./..//select")));
            return new SelectElement(select).Options.Select(e => e.Text).ToList().AsReadOnly();
        }

        public bool IsEditable(string columnName, int rowIndex)
        {
            var colIndex = ColumnIndex(columnName);
            if (colIndex < 0)
                throw new InvalidOperationException("No such column: " + columnName);
            var element = GetRowCellElements(rowIndex)[colIndex];
            //new Actions(driver).MoveToElement(element).Perform();
            element.ScrollIntoView();
            var checkbox = element.FindElements(By.CssSelector(".checkbox input")).FirstOrDefault();
            if (checkbox == null)
                return element.FindElements(By.XPath(".//a[text()='Edit']")).Any();
            else
                return checkbox.IsEnabled();
        }

        public bool IsSelected(int columnIndex, int rowIndex)
        {
            return GetRowCellElements(rowIndex)[columnIndex].FindElement(By.CssSelector(".checkbox input")).Selected;
        }

        public void ClickOnCheckBox(int columnIndex, int rowIndex)
        {
            GetRowCellElements(rowIndex)[columnIndex].FindElement(By.CssSelector(".checkbox")).Click();
        }

        public void ClickOnButtonInGrid(int columnIndex, int rowIndex)
        {
            GetRowCellElements(rowIndex)[columnIndex].FindElement(By.CssSelector("button")).Click();
        }

        public void ClickOnCell(int columnIndex, int rowIndex)
        {
            GetRowCellElements(rowIndex)[columnIndex].Click();
        }

        public void ClickOnCell(string columnName, int rowIndex)
        {
            ClickOnCell(ColumnIndex(columnName), rowIndex);
        }

        /// <summary>
        /// Column elements by column index
        /// </summary>
        /// <param name="index">index is 0-based</param>
        /// <returns></returns>
        private ReadOnlyCollection<IWebElement> GetColumnCellContentElements(int index)
        {
            // Find columnt elements
            // var xpath = $".//*[contains(@class, 'ui-grid-render-container-body')]//*[@class='ui-grid-canvas']//*[position()={index + 1}]/*[contains(@class, 'ui-grid-cell-contents')]";
            var xpath = $".//*[contains(@class, 'ui-grid-render-container-body')]//*[@class='ui-grid-canvas']//*[position()={index + 1}]/*[contains(@class, 'ui-grid-cell-contents') or contains(@class, 'report-text-down') or @uib-popover]";
            return gridContainer.FindElements(By.XPath(xpath));
        }

        private ReadOnlyCollection<IWebElement> GetColumnCellElements(int index)
        {
            var xpath = $".//*[contains(@class, 'ui-grid-render-container-body')]//*[@class='ui-grid-canvas']//*[position()={index + 1} and @ui-grid-cell]";
            return gridContainer.FindElements(By.XPath(xpath));
        }

        private ReadOnlyCollection<IWebElement> GetRowCellContentElements(int index)
        {
            // Find row elements
            var xpath = $".//*[(@role='grid' or @role='presentation') and contains(@class, 'body')]//*[contains(@class, 'ui-grid-row') and position()={index + 1}]//*[contains(@class, 'ui-grid-cell-contents') or @uib-popover]";
            return gridContainer.FindElements(By.XPath(xpath));
        }

        private List<IWebElement> GetRowCellElements(int index)
        {
            // Find row elements
            var xpath = $".//*[(@role='grid' or @role='presentation') and contains(@class, 'body')]//*[contains(@class, 'ui-grid-row') and position()={index + 1}]//*[@ui-grid-cell]";
            return gridContainer.FindElements(By.XPath(xpath)).ToList();
        }

        /// <summary>
        /// Row data
        /// </summary>
        /// <param name="index">index is 0-based</param>
        /// <returns></returns>
        public IDictionary<string, string> GetRow(int index)
        {
            var elements = GetRowCellContentElements(index);

            List<string> keys = new List<string>();
            foreach (var h in Headers)
            {
                for (int i = 0; true; i++)
                {
                    var key = i == 0 ? h : $"{h} ({i})";
                    if (!keys.Contains(key))
                    {
                        keys.Add(key);
                        break;
                    }
                }
            }

            return keys.Zip(GetTextContents(elements), (k, v) => new { k, v })
                .ToDictionary(x => x.k, x => x.v);
        }

        public IList<T> GetRows<T>(Func<IEnumerable<string>, IWebElement, T> rowCreator)
        {
            return Enumerable.Range(0, Count).Select(i => rowCreator(Headers, GetRowElement(i))).ToList();
        }

        public string GetEditableGridCellValue(int rowIndex, string columnName)
        {
            return GetEditableGridCellValue(rowIndex, ColumnIndex(columnName));
        }

        public string GetEditableGridCellValue(int rowIndex, int columnIndex)
        {
            return GetRowCellContentElements(rowIndex)[columnIndex].GetNodeText().Trim().Replace(" Edit", "");
        }

        public void ScrollToColumn(string columnName)
        {
            long scrollStep = 250;
            long scrollLeft = 0;
            while (scrollLeft < 50000)
            {
                driver.ExecuteJavaScript("arguments[0].scrollLeft = arguments[1];", ViewportElement.Unwrap(), scrollLeft);
                driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(15));
                WaitForGridRefreshCanceller();

                var newScrollLeft = driver.ExecuteJavaScript<long>("return arguments[0].scrollLeft;", ViewportElement.Unwrap());
                if (newScrollLeft <= scrollLeft - scrollStep)
                    break;
                if (Headers.Contains(columnName))
                {
                    GetColumnHeader(columnName).ScrollIntoView();
                    return;
                }
                scrollLeft = newScrollLeft + scrollStep;
            }

            throw new InvalidOperationException("No such column: " + columnName);
        }

        public void ScrollToRightmostColumn()
        {
            long scrollStep = 250;
            long scrollLeft = 0;
            while (scrollLeft < 50000)
            {
                driver.ExecuteJavaScript("arguments[0].scrollLeft = arguments[1];", ViewportElement.Unwrap(), scrollLeft);
                driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(15));
                WaitForGridRefreshCanceller();

                var newScrollLeft = driver.ExecuteJavaScript<long>("return arguments[0].scrollLeft;", ViewportElement.Unwrap());
                if (newScrollLeft <= scrollLeft - scrollStep)
                    break;
                scrollLeft = newScrollLeft + scrollStep;
            }
        }

        public bool ScrollToBottom()
        {
            var oldScrollTop = driver.ExecuteJavaScript<long>("return arguments[0].scrollTop;", ViewportElement.Unwrap());

            driver.ExecuteJavaScript("arguments[0].scrollTop = arguments[0].scrollHeight;", ViewportElement.Unwrap());
            driver.WaitForDiabloSpinner();
            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(15));
            WaitForGridRefreshCanceller();

            var newScrollTop = driver.ExecuteJavaScript<long>("return arguments[0].scrollTop;", ViewportElement.Unwrap());
            return newScrollTop != oldScrollTop;
        }

        public bool ScrollDown()
        {
            var oldScrollTop = driver.ExecuteJavaScript<long>("return arguments[0].scrollTop;", ViewportElement.Unwrap());

            driver.ExecuteJavaScript("arguments[0].scrollTop += arguments[0].clientHeight * 0.85;", ViewportElement.Unwrap());
            driver.WaitForDiabloSpinner();
            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(15));
            WaitForGridRefreshCanceller();

            var newScrollTop = driver.ExecuteJavaScript<long>("return arguments[0].scrollTop;", ViewportElement.Unwrap());
            return newScrollTop != oldScrollTop;
        }

        public int ColumnIndex(string columnName)
        {
            return Headers.ToList().FindIndex(s => s.Equals(columnName, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Column data
        /// </summary>
        /// <param name="index">index is 0-based</param>
        /// <returns></returns>
        public List<string> GetColumn(int index)
        {
            var items = GetTextContents(GetColumnCellContentElements(index));
            log.Debug($"UiGrid.GetColumn({index}) = {string.Join(", ", items)}");
            return items;
        }

        /// <summary>
        /// Column data by its header name
        /// </summary>
        /// <param name="columnName">column title</param>
        /// <returns></returns>
        public List<string> GetColumn(string columnName)
        {
            log.Debug($"UiGrid.GetColumn({columnName})");
            return GetColumn(ColumnIndex(columnName));
        }

        public List<decimal?> GetColumnOfDecimals(string columnName)
        {
            return GetColumn(columnName).Select(s => string.IsNullOrEmpty(s) ? (decimal?)null : s.ToDecimal()).ToList();
        }

        public List<DateTime?> GetColumnOfDates(string columnName)
        {
            return GetColumn(columnName).Select(s => string.IsNullOrEmpty(s) ? (DateTime?)null : DiabloHelper.ParseDate(s)).ToList();
        }

        public List<T> GetColumnOfEnums<T>(string columnName)
        {
            return GetColumn(columnName).Select(s => s.GetValueFromDescription<T>()).ToList();
        }

        public List<bool> GetColumnOfBools(string columnName)
        {
            return
                GetColumnCellElements(ColumnIndex(columnName))
                .Select(e => e.FindElement(By.CssSelector(".checkbox input")).Selected)
                .ToList();
        }

        private List<string> GetTextContents(IEnumerable<IWebElement> elements)
        {
            return elements.Select(e => e.GetNodeTextWithSpans()).ToList();
        }

        public DataTable GetData()
        {
            var result = new DataTable();

            foreach (string columnName in Headers)
            {
                result.Columns.Add(columnName);
            }

            int rowCount = Count;
            for (int rowIndex = 0; rowIndex < rowCount; ++rowIndex)
            {
                var rowElements = GetRowCellElements(rowIndex);
                var row = rowElements.Select(element =>
                {
                    var checkbox = element.FindElements(By.CssSelector(".checkbox input"));
                    var cellContents = element.FindElements(By.XPath(".//*[contains(@class, 'ui-grid-cell-contents')]"));
                    return checkbox.Count == 1 ? checkbox.Single().Selected.ToString() : cellContents.Any() ? GetTextContents(cellContents).Single() : null;
                });
                result.Rows.Add(row.ToArray());
            }

            return result;
        }


        private IWebElement GetRowCheckBox(int index)
        {
            // index-th checkbox
            var xpath = $"(.//*[contains(@class, 'ui-grid-viewport')]//*[contains(@class, 'ui-grid-icon-ok')])[{index + 1}]";
            return gridContainer.FindElement(By.XPath(xpath));
        }

        /// <summary>
        /// Select or deselect {index} row
        /// </summary>
        /// <param name="index">0-based number of the row</param>
        /// <param name="selected"></param>
        private void SetRowSelected(int index, bool selected)
        {
            if (selected != IsRowSelected(index))
            {
                var element = GetRowCheckBox(index);
                element.ClickOnceReady();
            }
        }

        public bool IsRowSelected(int index)
        {
            var checkbox = GetRowCheckBox(index);
            return checkbox.GetAttribute("class").Contains("ui-grid-row-selected");
        }

        public bool IsRowSelectable(int index)
        {
            var checkbox = GetRowCheckBox(index);
            return checkbox.Displayed;
        }

        public void SelectRow(int index)
        {
            SetRowSelected(index, true);
        }

        public void DeselectRow(int index)
        {
            SetRowSelected(index, false);
        }

        /// <summary>
        /// The zero-based index of the first occurrence of item within the <see cref="UiGrid"/>, if found; otherwise, –1.
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="value"></param>
        /// <returns>The zero-based index of the first occurrence of item within the <see cref="UiGrid"/>, if found; otherwise, –1.</returns>
        public int IndexOf(string columnName, string value)
        {
            return GetColumn(columnName).IndexOf(value);
        }

        public int IndexOf(Func<IDictionary<string, string>, bool> predicate)
        {
            int rowCount = Count;
            for (var index = 0; index < rowCount; ++index)
                if (predicate(GetRow(index)))
                    return index;
            return -1;
        }

        public void SelectWhere(string value, params string[] columnNames)
        {
            foreach (var columnName in columnNames)
            {
                var index = IndexOf(columnName, value);
                if (index >= 0)
                {
                    SelectRow(index);
                    return;
                }
            }

            throw new InvalidOperationException($"No such row: {string.Join("; ", columnNames)} = {value}");
        }

        public int SelectAllWhere(string columnName, string value)
        {
            var list = GetColumn(columnName);

            var rows = Enumerable.Range(0, list.Count)
                .Where(i => list[i].Contains(value));
            rows.ForEach(SelectRow);
            return rows.Count();
        }

        public int SelectAllWhere(Func<IDictionary<string, string>, bool> predicate)
        {
            var rows = Enumerable.Range(0, Count)
                .Where(i => predicate(GetRow(i)));
            rows.ForEach(SelectRow);
            return rows.Count();
        }

        public int SelectAllWhereEquals(int columnIndex, string value)
        {
            var list = GetColumn(columnIndex);

            var rows = Enumerable.Range(0, list.Count)
                .Where(i => list[i].Equals(value));
            rows.ForEach(SelectRow);
            return rows.Count();
        }

        public int SelectAllWhereEquals(string columnName, string value)
        {
            var list = GetColumn(columnName);

            var rows = Enumerable.Range(0, list.Count)
                .Where(i => list[i].Equals(value));
            rows.ForEach(SelectRow);
            return rows.Count();
        }

        public IWebElement GetRowElement(int index)
        {
            try
            {
                var xpath = $".//*[(@role='grid' or @role='presentation') and contains(@class, 'body')]//*[contains(@class, 'ui-grid-row') and position()={index + 1}]";
                return gridContainer.FindElement(By.XPath(xpath));
            }
            catch (System.Reflection.TargetInvocationException e) when (e.InnerException is NoSuchElementException)
            {
                throw new InvalidOperationException($"No such row: index = {index}", e);
            }
        }

        public bool IsEmpty()
        {
            var xpath = $".//*[(@role='grid' or @role='presentation') and contains(@class, 'body')]//*[contains(@class, 'ui-grid-row') and position()=1]";
            return gridContainer.FindElements(By.XPath(xpath)).Count == 0;
        }

        /// <summary>
        /// Click on {index} row
        /// </summary>
        /// <param name="index">0-based row number</param>
        public void ClickRow(int index)
        {
            // index-th row
            GetRowElement(index).ClickOnceReady();
        }

        public void ClickRow(Func<IDictionary<string, string>, bool> predicate)
        {
            int index = IndexOf(predicate);
            if (index >= 0)
                GetRowElement(index).ClickOnceReady();
            else
                throw new InvalidOperationException($"No row satisfying the predicate");
        }

        public void ClickRowWhere(string columnName, string value)
        {
            if (ColumnIndex(columnName) < 0)
                throw new InvalidOperationException($"No such column: {columnName}");

            var wait = new WebDriverWait(driver, filterTimeout)
            {
                Message = $"Wait for row value in column {columnName} = {value}"
            };
            wait.IgnoreExceptionTypes(typeof(InvalidOperationException));
            wait.Until(d => !DiabloHelper.IsSpinnerDisplayed(d) && IndexOf(columnName, value) != -1);
            var index = IndexOf(columnName, value);
            if (index < 0)
                throw new InvalidOperationException($"No such row: {columnName} = {value}");
            GetRowElement(index).ClickOnceReady();
        }

        private void ClickSelectAll()
        {
            selectAllCheckbox.ClickOnceReady();
        }

        public bool IsAllSelected => selectAllCheckbox.GetAttribute("class").Contains("ui-grid-all-selected");

        public IWebElement WrappedElement => gridContainer;

        public void SelectAll()
        {
            if (!IsAllSelected)
            {
                ClickSelectAll();
                driver.WaitForDiabloSpinner(2, 120);
            }
        }

        public void DeselectAll()
        {
            SelectAll();
            ClickSelectAll();
        }

        public void LogRowData()
        {
            const int maxRowCount = 5;

            int rowCount = Min(Count, maxRowCount);
            List<string> rowStrings = new List<string>(rowCount);
            rowStrings.Add($"UiGrid rows (Count = {Count}):");

            for (int rowIndex = 0; rowIndex < rowCount; ++rowIndex)
            {
                var row = GetRow(rowIndex);
                rowStrings.Add($"[{rowIndex}]: " + row.ToJsonString());
            }

            log.Debug(string.Join(Environment.NewLine, rowStrings));
        }

        public class UiGridRow : BaseEmComponent<UiGridRow>
        {
            //private UiGrid uiGrid;
            //private int rowIndex;
            private string[] headers;

            protected UiGridRow(/*UiGrid uiGrid,*/ IEnumerable<string> headers, /*int rowIndex,*/ IWebElement element)
                : base(element)
            {
                //this.uiGrid = uiGrid;
                //this.rowIndex = rowIndex;
                this.headers = headers.ToArray();

                InitGridFieldProperties();
            }

            public void ClickRow()
            {
                ((IWebElement)context).ClickOnceReady();
            }

            private void InitGridFieldProperties()
            {
                var elements = context.FindElements(By.XPath($".//*[contains(@class, 'ui-grid-cell-contents') or @uib-popover]"));

                for (int cellIndex = 0; cellIndex < elements.Count(); ++cellIndex)
                {
                    var header = headers[cellIndex];
                    var gridFieldProperty = GetType().GetProperties().FirstOrDefault(
                        p => p.GetCustomAttributes(typeof(GridFieldAttribute), false).Any(a => ((GridFieldAttribute)a).DisplayName == header));
                    if (gridFieldProperty == null)
                    {
                        var name = Regex.Replace(header, @"\(.*\)", " ");
                        name = name.Replace("%", " Percent ");
                        name = Regex.Replace(name, @"(\W|_)+", " ");
                        name = string.Join("", name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(w => (w.Substring(0, 1).ToUpper() + w.Substring(1).ToLower()).Trim()).Where(s => !string.IsNullOrEmpty(s)));
                        gridFieldProperty = GetType().GetProperties().FirstOrDefault(
                            p => p.Name == name
                            && p.GetCustomAttributes(typeof(GridFieldAttribute), false).Any(a => ((GridFieldAttribute)a).DisplayName == null));
                    }
                    if (gridFieldProperty != null)
                    {
                        var value = elements[cellIndex].GetNodeTextWithSpans();
                        if (typeof(string).IsAssignableFrom(gridFieldProperty.PropertyType))
                            gridFieldProperty.SetValue(this, value);
                        else if (typeof(decimal?).IsAssignableFrom(gridFieldProperty.PropertyType))
                            gridFieldProperty.SetValue(this, string.IsNullOrEmpty(value) ? (decimal?)null : decimal.Parse(value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands));
                        else if (typeof(DateTime?).IsAssignableFrom(gridFieldProperty.PropertyType))
                            gridFieldProperty.SetValue(this, string.IsNullOrEmpty(value) ? (DateTime?)null : DiabloHelper.ParseDate(value));
                        else if (typeof(bool?).IsAssignableFrom(gridFieldProperty.PropertyType))
                        {
                            var checkbox = elements[cellIndex].FindElements(By.CssSelector(".checkbox input")).FirstOrDefault();
                            gridFieldProperty.SetValue(this, checkbox?.Selected);
                        }
                    }
                }
            }
        }
    }
}