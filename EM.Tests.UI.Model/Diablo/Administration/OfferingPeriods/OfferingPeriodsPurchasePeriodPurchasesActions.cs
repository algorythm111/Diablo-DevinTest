using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsPurchasePeriodPurchasesActions : ActionsMenu<OfferingPeriodsPurchasePeriodPurchasesActions>
    {
        public OfferingPeriodsPurchasePeriodPurchasesActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool PreviewPurchaseDisplayed => IsDisplayedByText(ActionOptions.PreviewPurchase);
        public bool ApproveProcessPurchaseDisplayed => IsDisplayedByText(ActionOptions.ApproveProcessPurchase);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool DeleteEntirePurchaseDisplayed => IsDisplayedByText(ActionOptions.DeleteEntirePurchase);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);
        public bool RevealParticipantIdDisplayed => IsDisplayedByText(ActionOptions.RevealParticipantId);

        public bool ApproveProcessPurchaseEnabled => IsEnabled(ActionOptions.ApproveProcessPurchase);

        public NewPurchaseModal PreviewPurchase()
        {
            ClickOnAction(ActionOptions.PreviewPurchase);
            return new NewPurchaseModal(driver).Load();
        }

        public OfferingPeriodsPurchasePeriodPurchases ApproveProcessPurchase()
        {
            ClickOnAction(ActionOptions.ApproveProcessPurchase);
            new Alert(driver).ExpectingSucccess().Load();
            return new OfferingPeriodsPurchasePeriodPurchases(driver).Load();
        }

        public void DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            throw new NotImplementedException();
        }

        public OfferingPeriodsPurchasePeriodPurchases DeleteEntirePurchase()
        {
            ClickOnAction(ActionOptions.DeleteEntirePurchase);
            new ConfirmDialog(driver).Load().Ok();

            driver.WaitForDiabloSpinner();
            new Alert(driver).ExpectingSucccess().Load();
            return new OfferingPeriodsPurchasePeriodPurchases(driver).Load();
        }
        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
