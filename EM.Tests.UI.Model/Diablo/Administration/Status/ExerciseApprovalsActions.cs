using EM.Tests.UI.Model.Components;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Status
{
    public class ExerciseApprovalsActions : ActionsMenu<ExerciseApprovalsActions>
    {
        public ExerciseApprovalsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool ProcessApprovalsDisplayed => IsDisplayedByText(ActionOptions.ProcessApprovals);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);


        public void ProcessApprovals()
        {
            ClickOnAction(ActionOptions.ProcessApprovals);
            driver.WaitForDiabloSpinner();
            new Alert(driver).ExpectingSucccess().Load().Close();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
