using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication
{
    public class CustomNotificationsActions : ActionsMenu<CustomNotificationsActions>
    {
        public CustomNotificationsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool NewCustomNotificationDisplayed => IsDisplayedByText(ActionOptions.NewCustomNotification);
        public bool CloneSelectedDisplayed => IsDisplayedByText(ActionOptions.CloneSelected);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public NewCustomNotificationModal NewCustomNotification()
        {
            ClickOnAction(ActionOptions.NewCustomNotification);
            return new NewCustomNotificationModal(driver).Load();
        }

        public void CloneSelected()
        {
            ClickOnAction(ActionOptions.CloneSelected);
            throw new NotImplementedException();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public CustomNotifications DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            return new CustomNotifications(driver).Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
