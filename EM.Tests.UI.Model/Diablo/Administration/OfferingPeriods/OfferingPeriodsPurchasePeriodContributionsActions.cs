using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsPurchasePeriodContributionsActions : ActionsMenu<OfferingPeriodsPurchasePeriodContributionsActions>
    {
        public bool RevealParticipantIdDisplayed => IsDisplayedByText(ActionOptions.RevealParticipantId);

        public OfferingPeriodsPurchasePeriodContributionsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public NewContributionModal NewContribution()
        {
            ClickOnAction(ActionOptions.NewContribution);
            return new NewContributionModal(driver).Load();
        }

        public ConfirmDialog DeleteAll()
        {
            ClickOnAction(ActionOptions.DeleteAll);
            return new ConfirmDialog(driver).Load();
        }

        public Alert DeleteAllExpectingError()
        {
            DeleteAll().Ok();
            return new Alert(driver).ExpectingError().Load();
        }

        public void DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            throw new NotImplementedException();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
