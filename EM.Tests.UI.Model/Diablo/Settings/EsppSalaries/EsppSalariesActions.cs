using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings
{
    public class EsppSalariesActions : ActionsMenu<EsppSalariesActions>
    {
        public EsppSalariesActions(IWebDriver driver) : base(driver)
        {
        }

        public bool NewSalaryDisplayed => IsDisplayedByText(ActionOptions.NewSalary);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public EsppSalariesDetail NewSalary()
        {
            ClickOnAction(ActionOptions.NewSalary);
            return new EsppSalariesDetail(driver).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public EsppSalaries DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            new Alert(driver).ExpectingSucccess().Load();
            return new EsppSalaries(driver).Load();
        }

        public EsppSalaries ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
