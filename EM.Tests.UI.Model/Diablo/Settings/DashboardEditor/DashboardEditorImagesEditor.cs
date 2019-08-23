using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Home.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings.DashboardEditor
{
    public class DashboardEditorImagesEditor : BaseEmPage<DashboardEditorImagesEditor>
    {
        private const string PATH = "/em/Settings/DashboardEditor/Index";
        private const string FRAGMENT = "/Images";

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = "#typeSelection[name='typeSelection'][ng-model='ctrl.imageType']")]
        private IWebElement typeSelection;
        [FindsBy(How = How.CssSelector, Using = "#file-upload[ng-model='vm.fileBuffer']")]
        private IWebElement fileUpload;
        [FindsBy(How = How.CssSelector, Using = "#deleteBtn[ng-click='ctrl.deleteImg()']")]
        private IWebElement deleteBtn;
        [FindsBy(How = How.Id)]
        IWebElement announcementLogoCertent;
        [FindsBy(How = How.CssSelector, Using = "#uploadBtn[ng-click='ctrl.uploadImg();']")]
        private IWebElement uploadBtn;

#pragma warning restore 649, 169
        #endregion

        #region Accessors

        public string WidgetType => typeSelection.Value();
        public WidgetEnum WidgetTypeAsEnum => typeSelection.Value().GetValueFromDescription<WidgetEnum>();
        public DashboardEditorImagesEditor SelectWidgetType(WidgetEnum value) => EnterValue(typeSelection, value.GetDescription());
        public string WidgetImageFileName => announcementLogoCertent.Value();
        public DashboardEditorImagesEditor SetWidgetImageFileName(string value) => EnterValue(announcementLogoCertent, value);

        #endregion

        private ILoadableComponent parentPage;

        public DashboardEditorTabBar TabBar => new DashboardEditorTabBar(driver);

        public DashboardEditorImagesEditor(IWebDriver driver) : this(driver, null) { }

        public DashboardEditorImagesEditor(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentEqual(FRAGMENT);
            ElementDisplayed(typeSelection);
            EnsureSpinnerInactive();
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH);
            }
        }

        public DashboardEditorImagesEditor DeleteFile()
        {
            Alert.CloseAll(driver);
            deleteBtn.Click();

            Alert.WaitSpinning(driver);
            throw new NotImplementedException();
        }

        public DashboardEditorImagesEditor Upload()
        {
            Alert.CloseAll(driver);
            uploadBtn.Click();

            Alert.WaitSpinning(driver);
            throw new NotImplementedException();
        }
    }
}
