using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs
{
    public class ParticipantDetailsActions : ActionsMenu<ParticipantDetailsActions>
    {
        public ParticipantDetailsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveAndExit);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);
        public bool ViewGrantsDisplayed => IsDisplayedByText(ActionOptions.ViewGrants);
        public bool ViewTransactionsDisplayed => IsDisplayedByText(ActionOptions.ViewTransactions);

        public Alert Save()
        {
            ClickOnAction(ActionOptions.Save);
            var alert = new Alert(driver).ExpectingSucccess().Load();
            // new WebDriverWait(Driver, TimeSpan.FromSeconds(15)).Until(d => !DiabloHelper.IsSpinnerDisplayed(d));
            DiabloHelper.WaitForUniversalSpinner(driver, 0);
            return alert;
        }

        public Alert SaveAndContinue()
        {
            ClickOnAction(ActionOptions.Save);

            var confirmation = new TerminationConfirmationModal(driver).Load();
            confirmation.Continue();

            var alert = new Alert(driver).ExpectingSucccess().Load();
            DiabloHelper.WaitForUniversalSpinner(driver, 0);
            return alert;
        }

        public T Save<T>() where T : LoadableComponent<T>
        {
            ClickOnAction(ActionOptions.Save);
            return ((T)Activator.CreateInstance(typeof(T), driver)).Load();
        }

        /// <summary>
        /// Ex.: converting ISO to NQSO
        /// </summary>
        /// <returns></returns>
        public ConfirmDialog SaveExpectingConfirm()
        {
            ClickOnAction(ActionOptions.Save);
            return new ConfirmDialog(driver).Load();
        }

        public Alert SaveExpectingError()
        {
            ClickOnAction(ActionOptions.Save);
            return new Alert(driver).ExpectingError().Load();
        }

        public Alert SaveAndContinueExpectingError()
        {
            ClickOnAction(ActionOptions.Save);

            var confirmation = new TerminationConfirmationModal(driver).Load();
            confirmation.Continue();

            return new Alert(driver).ExpectingError().Load();
        }

        public ParticipantsList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new ParticipantsList(driver, null).Load();
        }

        public ParticipantsList ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new ParticipantsList(driver, null).Load();
        }

        public GrantsList ViewGrants()
        {
            ClickOnAction(ActionOptions.ViewGrants);
            return new GrantsList(driver, null).Load();
        }

        public EquityTransactionsList ViewTransactions()
        {
            ClickOnAction(ActionOptions.ViewTransactions);
            return new EquityTransactionsList(driver, null).Load();
        }
    }
}
