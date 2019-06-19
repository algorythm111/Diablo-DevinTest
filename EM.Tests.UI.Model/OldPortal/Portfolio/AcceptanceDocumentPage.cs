using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.OldPortal.Portfolio
{
    public class AcceptanceDocumentPage : BaseEmPage<AcceptanceDocumentPage>
    {
        public AcceptanceDocumentPage(IWebDriver driver, string parentHandle)
             : base(driver, parentHandle)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            return true;
        }

        protected override void ExecuteLoad()
        {
        }

        public string GetElementText(string id)
        {
            return driver.FindElement(By.Id(id)).Text;
        }
    }
}
