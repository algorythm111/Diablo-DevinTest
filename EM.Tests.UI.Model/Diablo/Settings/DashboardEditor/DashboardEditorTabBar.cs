using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Diablo.Settings.Plans;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Settings.DashboardEditor
{
    public class DashboardEditorTabBar : TabBar
    {
        const string TAB_MESSAGES_EDITOR = "Messages Editor";
        const string TAB_IMAGES_EDITOR = "Images Editor";

        public DashboardEditorTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool MessagesEditorDisplayed => IsDisplayedByUiSref(TAB_MESSAGES_EDITOR);
        public bool ImagesEditorDisplayed => IsDisplayedByUiSref(TAB_IMAGES_EDITOR);

        public DashboardEditorMessagesEditor OpenMessagesEditor()
        {
            ClickTabByText(TAB_MESSAGES_EDITOR);
            return new DashboardEditorMessagesEditor(driver).Load();
        }

        public DashboardEditorImagesEditor OpenImagesEditor()
        {
            ClickTabByText(TAB_IMAGES_EDITOR);
            return new DashboardEditorImagesEditor(driver).Load();
        }
    }
}
