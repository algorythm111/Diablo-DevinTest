using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary
{
    public class DocumentDetails : BaseEmPage<DocumentDetails>
    {
        const string PATH = "/em/Administration/Communication/Index";
        const string FRAGMENT_START = "/DocumentLibrary/Details/";

        public enum SearchOptions
        {
            Participants,
            Grants,
            Awards,
            Exercises,
            Securities,
            [Description("Security Issues")]
            SecurityIssues,
        }

        public DocumentDetailsActions Actions;
        public DocumentDetailsGridActions GridActions;

        #region Elements
#pragma warning disable 649
        /*
        // buttons
        [FindsBy(How = How.CssSelector, Using = "[ui-sref='DocumentLibrary'].btn")]
        IWebElement cancelButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveForm(false)']")]
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveForm()']")] // TODO old locator, remove
        IWebElement saveButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveForm(true)']")]
        IWebElement saveAndExitButton;
        */

        // Document details

        [FindsBy(How = How.Id, Using = "file-upload")]
        IWebElement fileUpload;

        [FindsBy(How = How.Id)]
        IWebElement fileName;

        [FindsBy(How = How.Id)]
        IWebElement documentCode;

        [FindsBy(How = How.Id)]
        IWebElement documentName;

        [FindsBy(How = How.Id)]
        IWebElement documentCategories;

        [FindsBy(How = How.Id)]
        IWebElement effectiveDate;

        [FindsBy(How = How.Id)]
        IWebElement documentDescription;

        [FindsBy(How = How.Id)]
        IWebElement mergeTypeDocument;

        // Document Links

        [FindsBy(How = How.Id)]
        IWebElement grantPkgCode;

        [FindsBy(How = How.Id)]
        IWebElement exercisePkgCode;

        [FindsBy(How = How.Id)]
        IWebElement publicFlag;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.docLibSvc.document.plans.selectedFilterItems']")]
        IWebElement plans;

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat=\"link in ctrl.docLibSvc.document.links | filter:'equityholder':true\"]")]
        IList<IWebElement> documentLinksEquityHolder;

        [FindsBy(How = How.CssSelector, Using = "[ng-change='ctrl.updateSearchOptionSelectionText()']")]
        IWebElement searchFor;

        [FindsBy(How = How.CssSelector, Using = "[name='searchBy'][value='equityHolderCode']")]
        IWebElement searchByEquityHolderCode;

        [FindsBy(How = How.Id)]
        IWebElement searchText;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.search()']")]
        IWebElement ctrlSearch;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        IWebElement gridContainer;

        [FindsBy(How = How.CssSelector, Using = "list-page[datapager='ctrl.participantDataPager']")]
        IWebElement participantDataPagerActions;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;
        readonly int id;

        readonly string fragment;

        public UiGrid Grid;

        public DocumentDetails(IWebDriver driver) : this(driver, null, -1) { }

        public DocumentDetails(IWebDriver driver, ILoadableComponent parentPage, int id)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;

            if (id >= 0) fragment = FRAGMENT_START + id;

            Actions = new DocumentDetailsActions(this, driver);
            GridActions = new DocumentDetailsGridActions(participantDataPagerActions, driver);
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentContains(FRAGMENT_START);
            this.ElementDisplayed(documentName);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[DocumentDetails] Spinner is displayed";
                return false;
            }

            if (id >= 0 && !id.Equals(Id))
            {
                UnableToLoadMessage = "[DocumentDetails] Invalid id";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && fragment != null)
            {
                parentPage.Load();
                driver.Open(PATH, fragment);
            }
        }

        public DocumentDetails SelectGrantPackageCodeLinked(string value)
        {
            grantPkgCode.Set(value);
            return this;
        }

        public DocumentDetails SelectExercisePackageCodeLinked(string value)
        {
            exercisePkgCode.Set(value);
            return this;
        }

        public string FileName => fileName.Value();
        public string DocumentCode => documentCode.Value();
        public string DocumentName => documentName.Value();
        public string DocumentCategoryAsString => documentCategories.Value();
        public string DocumentDescription => documentDescription.Value();
        public CheckboxElement MergeTypeDocument => new CheckboxElement(mergeTypeDocument);
        public CheckboxElement PublicFlag => new CheckboxElement(publicFlag);
        public MultiSelectPopup Plans => new MultiSelectPopup(plans);
        public IReadOnlyList<string> ParticipantsLinked => documentLinksEquityHolder.Select(e => e.Value()).ToList().AsReadOnly();

        public MultiSelectPopup OpenPlansLinkedSupressingWarning()
        {
            plans.Click();

            new WebDriverWait(driver, TimeSpan.FromSeconds(5)).While(d =>
            {
                var closeElements = d.FindElements(By.ClassName("_pendo-guide-content_"));
                var visibleCloseElements = closeElements.Where(e => e.IsDisplayed()).ToList();
                if (!visibleCloseElements.Any()) return false;
                visibleCloseElements.ForEach(e => e.Click());
                return true;
            });

            return Plans.Load();
        }

        public DocumentDetails SelectSearchFor(string value)
        {
            searchFor.Set(value);

            if (value == "Participants")
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until((Func<IWebDriver, bool>)(d =>
                {
                    var searchForIsEnabled = searchFor.IsEnabled();
                    var searchForIsDisplayed = searchFor.IsDisplayed();
                    var searchByEquityHolderCodeIsEnabled = searchByEquityHolderCode.IsEnabled();
                    var searchByEquityHolderCodeIsDisplayed = searchByEquityHolderCode.IsDisplayed();

                    base.log.Debug($"searchForIsEnabled : {searchForIsEnabled}");
                    base.log.Debug($"searchForIsDisplayed : {searchForIsDisplayed}");
                    base.log.Debug($"searchByEquityHolderCodeIsEnabled : {searchByEquityHolderCodeIsEnabled}");
                    base.log.Debug($"searchByEquityHolderCodeIsDisplayed : {searchByEquityHolderCodeIsDisplayed}");

                    return searchForIsEnabled && searchForIsEnabled && searchByEquityHolderCodeIsEnabled;
                }));
            }

            return this;
        }

        public DocumentDetails SelectSearchFor(SearchOptions value)
        {
            return SelectSearchFor(value.GetDescription());
        }

        public DocumentDetails EnterSearch(string value)
        {
            searchText.Set(value);
            return this;
        }

        public DocumentDetails SelectSearchByEquityHolderCode()
        {
            // <input type="radio" name="searchBy" id="" element-modifier="inputValModifier" value="equityHolderCode" ng-model="ctrl.pss.searchBy" class="ng-valid ng-touched ng-not-empty ng-dirty ng-valid-parse" aria-invalid="false" style="">

            var name = searchByEquityHolderCode.GetAttribute("name");
            var elementmodifier = searchByEquityHolderCode.GetAttribute("element-modifier");
            var value = searchByEquityHolderCode.GetAttribute("value");
            var ngmodel = searchByEquityHolderCode.GetAttribute("ng-model");
            var classAttribute = searchByEquityHolderCode.GetAttribute("class");

            searchByEquityHolderCode.ClickOnceReady();
            return this;
        }

        private void ClickSearch()
        {
            ctrlSearch.Click();
        }

        public DocumentDetails Search()
        {
            ClickSearch();
            Grid.Load();
            return this;
        }

        public DocumentDetails Save(string filePath, string documentName, string documentCategory)
        {
            ChooseFile(filePath);
            EnterName(documentName);
            SelectDocumentCategory(documentCategory);
            return Actions.Save();
        }

        public DocumentDetails ChooseFile(string value)
        {
            fileUpload.SendKeys(value);
            return new DocumentDetails(driver).Load();
        }

        public DocumentDetails EnterName(string value)
        {
            documentName.Set(value);
            return this;
        }

        public DocumentDetails SelectDocumentCategory(string value)
        {
            documentCategories.Set(value);
            return this;
        }

        public DocumentDetails SelectDocumentCategory(DocumentCategory value)
        {
            return SelectDocumentCategory(value.GetDescription());
        }

        public DocumentDetails EnterEffectiveDate(string value)
        {
            effectiveDate.Set(value);
            return this;
        }

        public DocumentDetails EnterEffectiveDate(DateTime value)
        {
            return EnterEffectiveDate(DiabloHelper.Date(value));
        }

        public DocumentDetails EnterDescription(string value)
        {
            documentDescription.Set(value);
            return this;
        }

        public IReadOnlyList<string> GrantPackageCodeLinkedOptions => grantPkgCode.Values();
    }
}
