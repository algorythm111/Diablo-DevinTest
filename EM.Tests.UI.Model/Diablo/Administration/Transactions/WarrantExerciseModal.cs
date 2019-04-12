using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Reflection;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class WarrantExerciseModal : Modal<WarrantExerciseModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement expirationDate;

#pragma warning restore 649
        #endregion

        public WarrantExerciseModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(expirationDate);

            return base.EvaluateLoadedStatus();
        }

        public WarrantExerciseModal EnterExpirationDate(string value)
        {
            expirationDate.Set(value);
            return this;
        }

        public WarrantExerciseModal EnterExpirationDate(DateTime value)
        {
            return EnterExpirationDate(DiabloHelper.Date(value));
        }


        public string ExpirationDate => expirationDate.Value();

        public WarrantDetails Save()
        {
            ClickCtrlOk();

            Alert.WaitSpinning(driver);
            DiabloHelper.WaitForDiabloSpinner(driver, 2, 15);
            new Alert(driver).ExpectingSucccess().Load();

            var warrantDetails = new WarrantDetails(driver).Load();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(TargetInvocationException));
            wait.Until(d => warrantDetails.WarrantStatusAsEnum == WarrantStatus.Exercised);

            return warrantDetails;
        }

        public WarrantDetails Cancel()
        {
            ClickCancel();
            return new WarrantDetails(driver).Load();
        }
    }
}
