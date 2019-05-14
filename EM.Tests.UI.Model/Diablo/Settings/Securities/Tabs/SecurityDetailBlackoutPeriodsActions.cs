using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class SecurityDetailBlackoutPeriodsActions : ActionsMenu<SecurityDetailBlackoutPeriodsActions>
    {
        public SecurityDetailBlackoutPeriodsActions(IWebDriver driver)
            : base(driver) { }


        public bool AddBlackoutPeriodDisplayed => IsDisplayedByText(ActionOptions.AddBlackoutPeriod);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);

        public BlackoutPeriodModal AddBlackoutPeriod()
        {
            ClickOnAction(ActionOptions.AddBlackoutPeriod);
            return new BlackoutPeriodModal(driver).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver);
        }

        public SecurityDetailBlackoutPeriods DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            return new SecurityDetailBlackoutPeriods(driver).Load();
        }

    }
}
