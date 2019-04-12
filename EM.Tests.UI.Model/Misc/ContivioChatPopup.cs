using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Misc
{
    public class ContivioChatPopup: BaseEmPage<ContivioChatPopup>
    {
        private const string PATH = "/uschat2/customerChat.aspx";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id, Using = "imgChatRequestForm")]
        private IWebElement logo;

#pragma warning restore 649
        #endregion

        public ContivioChatPopup(IWebDriver driver, string parentHandle)
            : base(driver, parentHandle)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathMatch(PATH);
            ElementDisplayed(logo);
            return true;
        }

        protected override void ExecuteLoad()
        {
        }
    }
}
