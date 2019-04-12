using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication
{
    public class NewCustomNotificationModal : Modal<NewCustomNotificationModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement notificationEvent;

        [FindsBy(How = How.Id)]
        private IWebElement daysBeforeEventToNotify;

        [FindsBy(How = How.Id)]
        private IWebElement fromAddress;

        [FindsBy(How = How.Id)]
        private IWebElement subject;

        [FindsBy(How = How.Id)]
        private IWebElement message;

        [FindsBy(How = How.Id)]
        private IWebElement participant;

        [FindsBy(How = How.Id)]
        private IWebElement SendToRole;

        [FindsBy(How = How.Id)]
        private IWebElement specificEmail;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveOrUpdate()']")]
        private IWebElement ctrlSaveOrUpdate;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.cancel()']")]
        private IWebElement ctrlCancel;

#pragma warning restore 649
        #endregion

        public NewCustomNotificationModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(notificationEvent);
            ElementDisplayed(fromAddress);
            ElementDisplayed(subject);
            ElementDisplayed(message);
            EnsureSpinnerInactive();
            return base.EvaluateLoadedStatus();
        }

        public string NotificationEvent => notificationEvent.Value();
        public string FromAddress => fromAddress.Value();
        public string Subject => subject.Value();
        public string Message => message.Value();

        public NewCustomNotificationModal SelectNotificationEvent(string value)
        {
            notificationEvent.Set(value);
            return this;
        }

        public NewCustomNotificationModal EnterDaysBeforeEventToNotify(int value)
        {
            daysBeforeEventToNotify.Set(value.ToString());
            return this;
        }

        public NewCustomNotificationModal EnterFromAddress(string value)
        {
            fromAddress.Set(value);
            return this;
        }

        public NewCustomNotificationModal EnterSubject(string value)
        {
            subject.Set(value);
            return this;
        }

        public NewCustomNotificationModal EnterMessage(string value)
        {
            message.Set(value);
            return this;
        }

        public NewCustomNotificationModal SelectsSendNotificationToParticipant()
        {
            participant.Click();
            return this;
        }

        public NewCustomNotificationModal SelectsSendNotificationToRole()
        {
            SendToRole.Click();
            return this;
        }

        public NewCustomNotificationModal SelectsSendNotificationToSpecificEmail()
        {
            specificEmail.Click();
            return this;
        }

        public CustomNotifications Save()
        {
            ctrlSaveOrUpdate.Click();
            WaitForClose(60);
            new Alert(driver).ExpectingSucccess().Load();
            return new CustomNotifications(driver).Load();
        }

        public CustomNotifications SaveNotificationToParticipant(string notificationEvent, string fromEmail, string subject, string message)
        {
            SelectNotificationEvent(notificationEvent);
            EnterFromAddress(fromEmail);
            EnterSubject(subject);
            EnterMessage(message);
            SelectsSendNotificationToParticipant();

            return Save();
        }

        public CustomNotifications Cancel()
        {
            ctrlCancel.Click();
            WaitForClose();
            return new CustomNotifications(driver).Load();
        }
    }
}
