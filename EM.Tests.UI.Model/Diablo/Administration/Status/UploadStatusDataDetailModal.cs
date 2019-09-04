using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Status
{
    public class UploadStatusDataDetailModal : Modal<UploadStatusDataDetailModal>
    {
        public class Column
        {
            public static readonly string RunLogId = "RUNLOGID";
            public static readonly string RowNum = "ROWNUM";
            public static readonly string ParticipantId = "PUID";
            public static readonly string EquityHolderCode = "EQUITYHOLDERCODE";
            public static readonly string FirstName = "FIRSTNAME";
            public static readonly string LastName = "LASTNAME";
            public static readonly string State = "STATE";
            public static readonly string Country = "COUNTRY";
            public static readonly string RelationshipToCompanyCode = "RELATIONSHIPTOCOMPANYCODE";
            public static readonly string HireDate = "HIREDATE";
            public static readonly string ExerciseTaxTreatmentId = "EXERCISETAXTREATMENTID";
            public static readonly string Key = "KEY";
            public static readonly string Field = "FIELD";
            public static readonly string Error = "ERROR";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog [ng-form='errorDetailForm']")]
        IWebElement formElement;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog [ng-form='errorDetailForm'] table thead > tr > th[ng-repeat^='col in ctrl.']")]
        IList<IWebElement> tableHeaders;

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog [ng-form='errorDetailForm'] table tbody > tr[ng-repeat='row in ctrl.currentPageDataRows track by $index']")]
        IList<IWebElement> tableRows;

#pragma warning restore 649
        #endregion

        public UploadStatusDataDetailModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(formElement);

            if (ModalTitle != "Upload Data Detail")
            {
                UnableToLoadMessage = "[UploadStatusDataDetailModal] Invalid ModalTitle";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        public void Close() => ClickCtrlOk();

        public IList<IDictionary<string, string>> GetRows()
        {
            var result = new List<IDictionary<string, string>>();

            var headers = tableHeaders.Select(e => e.Text).ToArray();
            foreach (var tableRow in tableRows)
            {
                var cells = tableRow.FindElements(By.XPath("td")).Select(e => e.Text).ToList();
                var row = new Dictionary<string, string>();

                for (int index = 0; index < headers.Length; index++)
                    row[headers[index]] = cells[index];
                result.Add(row);
            }

            return result;
        }
    }
}
