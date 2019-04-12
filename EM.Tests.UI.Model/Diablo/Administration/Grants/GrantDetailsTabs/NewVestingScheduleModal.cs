using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class NewVestingScheduleModal : Modal<NewVestingScheduleModal>
    {

#pragma warning disable 649

        [FindsBy(How = How.Id, Using = "newAsOfDate")]
        IWebElement newAsOfDate;

#pragma warning restore 649

        public NewVestingScheduleModal(IWebDriver driver)
            : base(driver)
        {
        }

        public string Date => newAsOfDate.Value();

        public NewVestingScheduleModal EnterDate(string value)
        {
            newAsOfDate.Set(value);
            return this;
        }

        public NewVestingScheduleModal EnterDate(DateTime value)
        {
            return EnterDate(DiabloHelper.Date(value));
        }

        public GrantDetailsVestingSchedule Save()
        {
            ClickSave();
            new Alert(driver).ExpectingSucccess().Load();
            return new GrantDetailsVestingSchedule(driver).Load();
        }

        public Alert SaveExpectingError()
        {
            ClickSave();
            return new Alert(driver).ExpectingError().Load();
        }

        public GrantDetailsVestingSchedule Exit()
        {
            return new GrantDetailsVestingSchedule(driver).Load();
        }
    }
}
