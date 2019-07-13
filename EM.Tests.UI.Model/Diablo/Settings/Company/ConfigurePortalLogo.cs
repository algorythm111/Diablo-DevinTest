using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class ConfigurePortalLogo : UiAccordeonSection<ConfigurePortalLogo>
    {
        public ConfigurePortalLogo(IWebElement element, ILineWriter output) : base(element, output)
        {
        }
#pragma warning disable 649


        [FindsBy(How = How.Id)]//control-label btn btn-default btn-file
        IWebElement displayLine1;
        [FindsBy(How = How.Id)]
        IWebElement displayLine2;
        [FindsBy(How = How.Id)]
        IWebElement displayLine3;
        [FindsBy(How = How.Id)]
        IWebElement participantPortalMessage;
#pragma warning restore 649

        public string DisplayLine1 { get { return displayLine1.Value(); } set { displayLine1.ClearAndSendKey(value); } }
        public string DisplayLine2 { get { return displayLine2.Value(); } set { displayLine2.ClearAndSendKey(value); } }
        public string DisplayLine3 { get { return displayLine3.Value(); } set { displayLine3.ClearAndSendKey(value); } }
        public string Message { get { return participantPortalMessage.Value(); } set { participantPortalMessage.ClearAndSendKey(value); } }

    }
}
