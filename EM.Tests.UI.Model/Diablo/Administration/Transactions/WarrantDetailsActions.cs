using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Details
{
    public class WarrantDetailsActions : ActionsMenu<WarrantDetailsActions>
    {
        public WarrantDetailsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveANDExit);
        public bool ExerciseWarrantDisplayed => IsDisplayedByText(ActionOptions.ExerciseWarrant);
        public bool ExerciseWarrantEnabled => IsEnabled(ActionOptions.ExerciseWarrant);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);

        public Alert Save()
        {
            ClickOnAction(ActionOptions.Save);
            return new Alert(driver).ExpectingSucccess().Load();
        }

        public void SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveANDExit);
            throw new NotImplementedException();
        }

        public WarrantExerciseModal ExerciseWarrant()
        {
            ClickOnAction(ActionOptions.ExerciseWarrant);
            return new WarrantExerciseModal(driver).Load();
        }

        public void ExitWithoutSaving()
        {
            throw new NotImplementedException();
        }
    }
}
