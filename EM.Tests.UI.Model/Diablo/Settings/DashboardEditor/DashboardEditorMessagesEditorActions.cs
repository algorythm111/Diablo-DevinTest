using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Settings.DashboardEditor
{
    public class DashboardEditorMessagesEditorActions : ActionsMenu<DashboardEditorMessagesEditorActions>
    {
        public DashboardEditorMessagesEditorActions(IWebDriver Driver)
            : base(Driver) { }

        public bool NewMessageDisplayed => IsDisplayedByText(ActionOptions.NewMessage);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);

        //public DashboardEditorNewMessageModal NewMessage()
        //{
        //    ClickOnAction(ActionOptions.NewMessage);
        //    return new DashboardEditorNewMessageModal(driver).Load();
        //}

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public Alert DeleteAndConfirm()
        {
            Alert.CloseAll(driver);
            DeleteSelected().Ok();

            Alert.WaitSpinning(driver);
            return new Alert(driver).Load();
        }
    }
}
