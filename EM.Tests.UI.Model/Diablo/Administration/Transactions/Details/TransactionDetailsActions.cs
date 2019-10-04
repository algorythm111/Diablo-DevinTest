using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Details
{
    public class TransactionDetailsActions<T> : ActionsMenu<TransactionDetailsActions<T>> where T : LoadableComponent<T>
    {
        public TransactionDetailsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveEnabled => IsEnabled(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveANDExit);
        public bool SaveAndExitEnabled => IsEnabled(ActionOptions.SaveANDExit);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);
        public bool ViewParticipantRecordDisplayed => IsDisplayedByText(ActionOptions.ViewParticipantRecord);
        public bool ViewGrantRecordDisplayed => IsDisplayedByText(ActionOptions.ViewGrantRecord);
        public bool RecalculateAndSaveDisplayed => IsDisplayedByText(ActionOptions.RecalculateAndSave);
        public bool RecalculateAndSaveEnabled => IsEnabled(ActionOptions.RecalculateAndSave);
        public bool SaveAsTransactedDisplayed => IsDisplayedByText(ActionOptions.SaveAsTransacted);
        public bool SaveAsTransactedEnabled => IsEnabled(ActionOptions.SaveAsTransacted);
        public bool SaveAsSettledDisplayed => IsDisplayedByText(ActionOptions.SaveAsSettled);
        public bool SaveAsSettledEnabled => IsEnabled(ActionOptions.SaveAsSettled);

        public T Save()
        {
            ClickOnAction(ActionOptions.Save);
            Alert.WaitSpinning(driver);
            return LoadPage<T>();
        }

        public void RecalculateAndSave()
        {
            ClickOnAction(ActionOptions.RecalculateAndSave);
            //return new Alert(Driver).ExpectingSucccess().Load(); // TODO the success alert does not appear any more, may be a bug
            Alert.WaitSpinning(driver);
            DiabloHelper.WaitForUniversalSpinner(driver);
            driver.WaitForPendingRequestsAndDigestCycle();
        }

        public EquityTransactionsList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveANDExit);
            return new EquityTransactionsList(driver).Load();
        }

        public EquityTransactionsList ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new EquityTransactionsList(driver).Load();
        }

        public ParticipantDetailsProfile ViewParticipantRecord()
        {
            ClickOnAction(ActionOptions.ViewParticipantRecord);
            return new ParticipantDetailsProfile(driver).Load();
        }

        public GrantDetailsProfile ViewGrantRecord()
        {
            ClickOnAction(ActionOptions.ViewGrantRecord);
            return new GrantDetailsProfile(driver).Load();
        }

        public T SaveAsTransacted()
        {
            ClickOnAction(ActionOptions.SaveAsTransacted);
            //return new Alert(Driver).ExpectingSucccess().Load(); // TODO the success alert does not appear any more, may be a bug
            Alert.WaitSpinning(driver);
            return LoadPage<T>();
        }

        public T SaveAsSettled()
        {
            ClickOnAction(ActionOptions.SaveAsSettled);
            //return new Alert(Driver).ExpectingSucccess().Load(); // TODO the success alert does not appear any more, may be a bug
            Alert.WaitSpinning(driver);
            return LoadPage<T>();
        }

        public Alert SaveAsTransactedExpectingError()
        {
            ClickOnAction(ActionOptions.SaveAsTransacted);
            Alert.WaitSpinning(driver);
            driver.WaitForDiabloSpinner();
            return new Alert(driver).ExpectingError().Load();
        }

        public Alert SaveAsSettledExpectingError()
        {
            ClickOnAction(ActionOptions.SaveAsSettled);
            Alert.WaitSpinning(driver);
            return new Alert(driver).ExpectingError().Load();
        }

        public Alert SaveExpectingError()
        {
            ClickOnAction(ActionOptions.Save);
            Alert.WaitSpinning(driver);
            return new Alert(driver).ExpectingError().Load();
        }

        public ExerciseSummaryModal PrintSummary()
        {
            ClickOnAction(ActionOptions.PrintSummary);
            return new ExerciseSummaryModal(driver).Load();
        }
    }
}
