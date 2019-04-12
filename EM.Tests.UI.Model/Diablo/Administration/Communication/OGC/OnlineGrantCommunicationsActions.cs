using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Communication.OGC;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary
{
    public class OnlineGrantCommunicationsActions : ActionsMenu<OnlineGrantCommunicationsActions>
    {
        public OnlineGrantCommunicationsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool NewDocumentEnabled => IsEnabled(ActionOptions.NewDocument);

        public bool NewDocumentDisplayed => IsDisplayedByText(ActionOptions.NewDocument);
        public bool ReleaseGrantsInPackageForViewingDisplayed => IsDisplayedByText(ActionOptions.ReleaseGrantsInPackageForViewing);
        public bool UnreleaseAllGrantsInPackageDisplayed => IsDisplayedByText(ActionOptions.UnreleaseAllGrantsInPackage);
        public bool SendNotificationToNotAcceptedDisplayed => IsDisplayedByText(ActionOptions.SendNotificationToNotAccepted);

        public AddNewDocumentModal NewDocument()
        {
            ClickOnAction(ActionOptions.NewDocument);
            return new AddNewDocumentModal(driver).Load();
        }

        public OnlineGrantCommunications ReleaseGrantsInPackageForViewing()
        {
            ClickOnAction(ActionOptions.ReleaseGrantsInPackageForViewing);
            new Alert(driver).ExpectingSucccess().Load();
            driver.WaitForDiabloSpinner(2, 30);
            return new OnlineGrantCommunications(driver).Load();
        }

        public OnlineGrantCommunications UnreleaseAllGrantsInPackage()
        {
            ClickOnAction(ActionOptions.UnreleaseAllGrantsInPackage);
            new Alert(driver).ExpectingSucccess().Load();
            driver.WaitForDiabloSpinner(2, 30);
            return new OnlineGrantCommunications(driver).Load();
        }

        public SendNotificationToNotAcceptedModal SendNotificationToNotAccepted()
        {
            ClickOnAction(ActionOptions.SendNotificationToNotAccepted);
            return new SendNotificationToNotAcceptedModal(driver).Load();
        }
    }
}
