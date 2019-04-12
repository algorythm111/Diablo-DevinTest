using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts
{
    public class SendNotificationModal : Modal<SendNotificationModal>
    {
        #region
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement fromEmailAddress;

        [FindsBy(How = How.Id)]
        IWebElement subject;

        [FindsBy(How = How.Id)]
        IWebElement emailBody;

        [FindsBy(How = How.Id)]
        IWebElement notificationTarget;

        [FindsBy(How = How.CssSelector, Using = "button[ng-click='ctrl.send()']")]
        IWebElement send;

#pragma warning restore 649
        #endregion


        public SendNotificationModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(send);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[SendNotificationModal] spinner is displayed";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Select defined option from Target group dropdown
        /// </summary>
        /// <param name="target">Option to select</param>
        public SendNotificationModal SelectTargetGroup(string target)
        {
            notificationTarget.Set(target);
            return this;
        }

        /// <summary>
        /// Click on 'Send Notification' button
        /// </summary>
        public UserAccountsList SendNotification()
        {
            send.Click();
            return new UserAccountsList(driver).Load();
        }

        /// <summary>
        /// Type text to 'from' field
        /// </summary>
        /// <param name="value"></param>
        public SendNotificationModal EnterFromEmail(string value)
        {
            fromEmailAddress.Set(value);
            return this;
        }

        /// <summary>
        /// Type text to subject field
        /// </summary>
        /// <param name="value"></param>
        public SendNotificationModal EnterSubject(string value)
        {
            subject.Set(value);
            return this;
        }

        /// <summary>
        /// Type text to email text field 
        /// </summary>
        /// <param name="value"></param>
        public SendNotificationModal EnterEmailBody(string value)
        {
            emailBody.Set(value);
            return this;
        }
    }
}
