using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Status
{
    public class UploadStatusErrorDetailModal : Modal<UploadStatusErrorDetailModal>
    {
        public class Column
        {
            public static readonly string RowNumber = "Row Number";
            public static readonly string UniqueID = "Unique ID";
            public static readonly string EquityholderCode = "Equityholder Code";
            public static readonly string MissingEquityholderCode = "Missing Equityholder Code";
            public static readonly string MissingInvalidEquityholderCode = "Missing/Invalid Equityholder Code";
            public static readonly string MissingFirstLastOrOwnerName = "Missing First/Last or Owner Name";
            public static readonly string MissingState = "Missing State";
            public static readonly string DistrictRegionRequiresState = "District/Region requires State";
            public static readonly string MissingCountry = "Missing Country";
            public static readonly string StateRequiresCountry = "State requires Country";
            public static readonly string MissingInvalidRelationshipToCompanycode = "Missing/Invalid Relationship to Companycode";
            public static readonly string InvalidHireDate = "Invalid Hire Date";
            public static readonly string InvalidTerminationDate = "Invalid Termination Date";
            public static readonly string MissingTerminationReason = "Missing Termination Reason";
            public static readonly string MissingExerciseTaxTreatmentId = "Missing Exercise TaxtreatmentId";
            public static readonly string TerminationDateGreaterThenHireDate = "TerminationDate greater then HireDate";
            public static readonly string InvalidClientCompanyId = "Invalid Client CompanyId";
            public static readonly string InvalidCountryCode = "Invalid CountryCode";
            public static readonly string InvalidCountryofResidenceCode = "Invalid CountryofResidence Code";
            public static readonly string InvalidCompensationSourceCountryCode = "Invalid Compensation Source CountryCode";
            public static readonly string RowLevelError = "Row Level Error";
            public static readonly string InvalidBirthDate = "Invalid Birth Date";
            public static readonly string InvalidHomeCountryCode = "Invalid HomeCountry Code";
            public static readonly string InvalidHostCountryCode = "Invalid HostCountry Code";
            public static readonly string InvalidExpatriateStatusCode = "Invalid Expatriate Status Code";
            public static readonly string DuplicateTaxID = "Duplicate TaxID";
            public static readonly string MissingInvalidAsOfDate = "Missing/Invalid AsOfDate";
            public static readonly string InvalidAnnualSalary = "Invalid Annual Salary";
            public static readonly string InvalidRetEligibilityDate = "Invalid Ret. Eligibility Date";
            public static readonly string InvalidSection16InsiderFlag = "Invalid Section16 Insider Flag";
            public static readonly string InvalidSuspendVestFlag = "Invalid Suspend Vest Flag";
            public static readonly string EqtyhldrAlreadyExists = "Eqtyhldr alrdy exts";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog [ng-form='errorDetailForm']")]
        IWebElement formElement;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog [ng-form='errorDetailForm'] table thead > tr > th[ng-repeat='col in ctrl.columns']")]
        IList<IWebElement> tableHeaders;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog [ng-form='errorDetailForm'] table tbody > tr[ng-repeat='row in ctrl.currentPageData']")]
        IList<IWebElement> tableRows;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog [ng-csv='ctrl.getExportData()']")]
        private IWebElement exportButton;

#pragma warning restore 649
        #endregion

        public UploadStatusErrorDetailModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(formElement);

            if (ModalTitle != "Error Detail")
            {
                UnableToLoadMessage = "[UploadStatusErrorDetailModal] Invalid ModalTitle";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        public void Close() => ClickCtrlOk();

        public DataTable Export()
        {
            string fileName = WebDriverDownloader.GetInstance(driver).InvokeDownload(() => exportButton.Click());
            return DiabloHelper.CsvToDataTable(fileName);
        }

        public IDictionary<string, IList<string>> GetErrors()
        {
            var result = new Dictionary<string, IList<string>>();

            var headers = tableHeaders.Select(e => e.Text).ToArray();
            foreach (var tableRow in tableRows)
            {
                var cells = tableRow.FindElements(By.XPath("td")).Select(e => e.Text).ToList();

                string id = cells[1];
                if (!result.ContainsKey(id))
                    result.Add(id, new List<string>());
                var errors = result[id];

                for (int index = 2; index < headers.Length; index++)
                    if (cells[index] == "X")
                        errors.Add(headers[index]);
            }

            return result;
        }
    }
}
