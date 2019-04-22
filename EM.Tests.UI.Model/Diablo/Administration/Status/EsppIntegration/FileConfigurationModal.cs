using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Status.EsppIntegration
{
    public class FileConfigurationModal : Modal<FileConfigurationModal>
    {

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement fileID;

        [FindsBy(How = How.Id)]
        private IWebElement type;

        [FindsBy(How = How.Id)]
        private IWebElement fileName;

        [FindsBy(How = How.Id)]
        private IWebElement filter;

        [FindsBy(How = How.Id)]
        private IWebElement siteID;

        [FindsBy(How = How.Id)]
        private IWebElement format;

        [FindsBy(How = How.Id)]
        private IWebElement headerFooter;

        [FindsBy(How = How.Id)]
        private IWebElement useDateRangeLookback;

        [FindsBy(How = How.Id)]
        private IWebElement lookBackDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.filterConfig.lookBackTime']")]
        private IWebElement lookBackTime;

        [FindsBy(How = How.Id)]
        private IWebElement scheduleType;

        [FindsBy(How = How.Id)]
        private IWebElement scheduleDay;

        [FindsBy(How = How.Id)]
        private IWebElement holidayProcessing;

        [FindsBy(How = How.Id)]
        private IWebElement biweeklyDate;

        [FindsBy(How = How.CssSelector, Using = "[date-model='ctrl.filterConfig.startDate'] #startDate")]
        private IWebElement startDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.filterConfig.startTime']")]
        private IWebElement startTime;

#pragma warning restore 649
        #endregion

        private bool isNewFileConfiguration;

        public FileConfigurationModal(IWebDriver driver, bool isNewFileConfiguration)
            : base(driver)
        {
            this.isNewFileConfiguration = isNewFileConfiguration;
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(fileID);

            var expectedModalTitle = isNewFileConfiguration ? "Add New File Configuration" : "Edit File Configuration";
            if (ModalTitle != expectedModalTitle)
            {
                SetUnableToLoadMessageAndThrow("Invalid ModalTitle");
            }

            return base.EvaluateLoadedStatus();
        }

        public MultiSelectPopup Filter => new MultiSelectPopup(filter);
        public MultiSelectPopup SiteId => new MultiSelectPopup(siteID);

        public CheckboxElement IncludeHeaderFooter => new CheckboxElement(headerFooter);
        public CheckboxElement UseDateRangeLookback => new CheckboxElement(useDateRangeLookback);
        public TimePickerElement LookBackTime => new TimePickerElement(driver, lookBackTime);
        public DateTime? LookBackDate => GetNullableDate(lookBackDate);
        public bool LookBackTimeDisplayed => lookBackTime.IsDisplayed();
        public bool LookBackDateDisplayed => lookBackDate.IsDisplayed();

        public string Schedule => scheduleType.Value();
        public string ScheduleDay => scheduleDay.Value();
        public DateTime StartDate => GetDate(startDate);
        public FileConfigurationModal EnterStartDate(DateTime value) => EnterDate(startDate, value);
        public TimePickerElement StartTime => new TimePickerElement(driver, startTime);

        public FileConfigurationModal EnterFileIdentifier(string value)
        {
            fileID.Set(value);
            return this;
        }


        public FileConfigurationModal SelectType(string value)
        {
            type.Set(value);
            return this;
        }

        public FileConfigurationModal EnterFileName(string value)
        {
            fileName.Set(value);
            return this;
        }

        public FileConfigurationModal SelectFileFormat(string value)
        {
            format.Set(value);
            return this;
        }

        // ---
        public FileConfigurationModal SelectSchedule(string value)
        {
            scheduleType.Set(value);
            return this;
        }

        public FileConfigurationModal SelectScheduleDay(string value)
        {
            scheduleDay.Set(value);
            return this;
        }

        public FileConfigurationModal SelectScheduleDay(DayOfWeek value)
        {
            new SelectElement(scheduleDay).SelectByValue($"string:{value.ToString()}");
            return this;
        }

        public FileConfigurationModal SelectHolidayProcessing(string value)
        {
            holidayProcessing.Set(value);
            return this;
        }

        public FileConfigurationModal EnterBiweeklyDate(string value)
        {
            biweeklyDate.Set(value);
            return this;
        }

        public FileConfigurationModal EnterLookBackDate(DateTime dateTime)
        {
            lookBackDate.Set(DiabloHelper.Date(dateTime));
            return this;
        }

        public EsppExportFilter Save()
        {
            ClickSave();
            return new EsppExportFilter(driver).Load();
        }

        public Alert SaveExpectingError()
        {
            return ClickSaveExpectingAlert().ExpectingError().Load();
        }
    }
}
