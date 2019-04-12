using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class ToolbarMenu
    {
        readonly IWebElement element;

        public ToolbarMenu(IWebElement element)
        {
            this.element = element;
        }

        protected void ClickByName(string name)
        {
            element.FindElement(By.Name(name)).Click();
        }

        public ReportsLoader EnableInteractivity()
        {
            ClickByName("ENABLE_IV");

            //TODO remove this?
            new WebDriverWait(element.GetDriver(), TimeSpan.FromSeconds(30))
                .Until(ExpectedConditions.ElementIsVisible(By.ClassName("actuate_viewer_group_button_js3")));

            return new ReportsLoader(element.GetDriver(), null).Load();
        }

        public ReportsLoader DisableInteractivity()
        {
            ClickByName("DISABLE_IV");
            return new ReportsLoader(element.GetDriver(), null).Load();
        }

        public void Undo()
        {
            throw new NotFoundException();
        }

        public void Redo()
        {
            throw new NotFoundException();
        }

        public void ExportContent()
        {
            throw new NotFoundException();
        }

        public void ExportData()
        {
            throw new NotFoundException();
        }

        public void Print()
        {
            throw new NotFoundException();
        }
    }
}