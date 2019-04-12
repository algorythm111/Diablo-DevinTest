using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication.OGC
{
    public class SendNotificationToNotAcceptedModal : Modal<SendNotificationToNotAcceptedModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement fromAddress;

        [FindsBy(How = How.Id)]
        IWebElement subject;

        [FindsBy(How = How.Id)]
        IWebElement emailText;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.sendEmail()']")]
        IWebElement sendButton;

#pragma warning restore 649
        #endregion

        public SendNotificationToNotAcceptedModal(IWebDriver driver) : base(driver)
        {
        }

        public SendNotificationToNotAcceptedModal EnterFromAddress(string value)
        {
            fromAddress.Set(value);
            return this;
        }

        public SendNotificationToNotAcceptedModal EnterSubject(string value)
        {
            subject.Set(value);
            return this;
        }

        public SendNotificationToNotAcceptedModal EnterEmailText(string value)
        {
            emailText.Set(value);
            return this;
        }

        public Alert Send()
        {
            sendButton.Click();
            WaitForClose();
            driver.WaitForDiabloSpinner();
            Alert.WaitSpinning(driver);
            return new Alert(driver).ExpectingSucccess().Load();
        }

        public Alert Send(string from, string subject, string text)
        {
            EnterFromAddress(from);
            EnterSubject(subject);
            EnterEmailText(text);
            return Send();
        }
    }
}
