using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class GrantDetailsActions : ActionsMenu<GrantDetailsActions>
    {
        public GrantDetailsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveAndExit);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);
        public bool NewOptionExerciseDisplayed => IsDisplayedByText(ActionOptions.NewOptionExercise);
        public bool NewRsEventDisplayed => IsDisplayedByText(ActionOptions.NewRsEvent);
        public bool NewPerformanceEventDisplayed => IsDisplayedByText(ActionOptions.NewPerformanceEvent);
        public bool ViewParticipantRecordDisplayed => IsDisplayedByText(ActionOptions.ViewParticipantRecord);
        public bool ViewGrantPackageDisplayed => IsDisplayedByText(ActionOptions.ViewGrantPackage);
        public bool CancelOrReplaceGrantDisplayed => IsDisplayedByText(ActionOptions.CancelOrReplaceGrant);
        public bool Iso422AdjustmentDisplayed => IsDisplayedByText(ActionOptions.Iso422Adjustment);

        /// <summary>
        /// Press Actions, select Save expecting success <see cref="Alert"/>
        /// </summary>
        /// <returns></returns>
        public Alert Save()
        {
            ClickOnAction(ActionOptions.Save);
            Alert.WaitSpinning(driver);
            driver.WaitForDiabloSpinner();
            return new Alert(driver).ExpectingSucccess().Load();
        }

        /// <summary>
        /// Press Actions, select Save expecting error <see cref="Alert"/>
        /// </summary>
        /// <returns></returns>
        public Alert SaveExpectingError()
        {
            ClickOnAction(ActionOptions.Save);
            return new Alert(driver).ExpectingError().Load();
        }

        public Alert SaveExpectingWarning()
        {
            ClickOnAction(ActionOptions.Save);
            return new Alert(driver).ExpectingWarning().Load();
        }

        /// <summary>
        /// Press Actions, select Save expecting the <see cref="ConfirmDialog"/>
        /// </summary>
        /// <returns></returns>
        public ConfirmDialog SaveExpectingConfirm()
        {
            ClickOnAction(ActionOptions.Save);
            return new ConfirmDialog(driver).Load();
        }

        /// <summary>
        /// Press Actions, select Save, press OK in confirmation dialog
        /// </summary>
        /// <returns></returns>
        public Alert SaveAndConfirm()
        {
            SaveExpectingConfirm().Ok();
            return new Alert(driver).ExpectingSucccess().Load();
        }

        /// <summary>
        /// Press Actions, select Save Exit
        /// </summary>
        /// <returns></returns>
        public GrantsList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new GrantsList(driver, null).Load();
        }

        public GrantsList ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new GrantsList(driver, null).Load();
        }

        public NewOptionExercisePage NewOptionExercise()
        {
            ClickOnAction(ActionOptions.NewOptionExercise);
            return new NewOptionExercisePage(driver).Load();
        }

        public Alert NewOptionExerciseExpectingError()
        {
            ClickOnAction(ActionOptions.NewOptionExercise);
            return new Alert(driver).ExpectingError().Load();
        }

        public ProcessRsEventsPage NewRsEvent()
        {
            ClickOnAction(ActionOptions.NewRsEvent);
            return new ProcessRsEventsPage(driver, null).Load();
        }

        public ProcessPerformanceEvents NewPerformanceEvent()
        {
            ClickOnAction(ActionOptions.NewPerformanceEvent);
            return new ProcessPerformanceEvents(driver, null).Load();
        }

        public ParticipantDetailsProfile ViewParticipantRecord()
        {
            ClickOnAction(ActionOptions.ViewParticipantRecord);
            return new ParticipantDetailsProfile(driver).Load();
        }

        public Iso422AdjustmentModal Iso422Adjustment()
        {
            ClickOnAction(ActionOptions.Iso422Adjustment);
            return new Iso422AdjustmentModal(driver).Load();
        }

        public ViewGrantPackageModal ViewGrantPackage()
        {
            ClickOnAction(ActionOptions.ViewGrantPackage);
            return new ViewGrantPackageModal(driver).Load();
        }

        public GrantModificationModal CancelReplaceGrant()
        {
            ClickOnAction(ActionOptions.CancelOrReplaceGrant);
            return new GrantModificationModal(driver).Load();
        }
    }
}
