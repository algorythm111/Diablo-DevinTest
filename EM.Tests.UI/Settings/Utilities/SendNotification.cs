using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Linq;
using EM.Tests.Core;

namespace EM.Tests.UI.Settings.Utilities
{
    [Priority(2)]
    public class SendNotification : BaseDiabloTest
    {
        public EquityHolder EquityHolder1 { get; private set; }
        public EquityHolder EquityHolder2 { get; private set; }
        public string BaseName { get; private set; }

        readonly string fromEmail = "test@automation.com";

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            BaseName = StaticRandom.GetString();
            EquityHolder1 = CreateEquityHolder(BaseName + "-1");
            EquityHolder2 = CreateEquityHolder(BaseName + "-2");
        }

        EquityHolder CreateEquityHolder(string code)
        {
            var eHolder = new EquityHolder();
            eHolder.FirstName = "bot";
            eHolder.LastName = code;
            eHolder.AsOfDate = new DateTime(2001, 1, 1);
            eHolder.EquityHolderCode = eHolder.FirstName + eHolder.LastName;
            eHolder.EquityHolderCompanyInfo.HireDate = new DateTime(2001, 1, 1);
            eHolder.CompanyId = CompanyId;
            eHolder.EmailAddress = code + "@example.com";

            eHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(eHolder);
            return eHolder;
        }

        [TearDown]
        public void TearDown()
        {
            DeleteNotifications(EquityHolder1.EmailAddress, fromEmail);
            DeleteNotifications(EquityHolder2.EmailAddress, fromEmail);
        }

        [Test]
        public void SendNotificationForSingleUser_TC18098()
        {
            UserAccountsList.Load().FilterByParticipantId(EquityHolder1.EquityHolderCode);
            UserAccountsList.SelectAllRows();
            SendNotificationFlow();

            var wait = new DefaultWait<SendNotification>(this);
            wait.Timeout = TimeSpan.FromSeconds(10);
            wait.Until(t =>
            {
                var c1 = CountNotifications(t.EquityHolder1.EmailAddress, fromEmail);
                wait.Message = $"c1 = {c1}";
                return c1 == 1;
            });
        }


        [Test]
        public void SendNotificationForMoreThanOneUser_TC18099()
        {
            UserAccountsList.Load();
            UserAccountsList.FilterByParticipantId(BaseName);
            UserAccountsList.Grid.SelectAll();
            SendNotificationFlow();

            var wait = new DefaultWait<SendNotification>(this);
            wait.Timeout = TimeSpan.FromSeconds(10);
            wait.Until(t =>
            {
                var c1 = CountNotifications(t.EquityHolder1.EmailAddress, fromEmail);
                var c2 = CountNotifications(t.EquityHolder2.EmailAddress, fromEmail);
                wait.Message = $"c1 = {c1}, c2 = {c2}";
                return c1 == 1 && c2 == 1;
            });
        }

        void SendNotificationFlow()
        {
            var sendNotification = UserAccountsListActions.ClickSendNotification();
            sendNotification.EnterFromEmail(fromEmail);
            sendNotification.EnterSubject("Nullam suscipit ante pretium");
            sendNotification.EnterEmailBody("Lorem ipsum dolor sit amet, consectetur adipiscing elit.");
            sendNotification.SelectTargetGroup("Selected Users");
            sendNotification.SendNotification();
        }

        int CountNotifications(string emailTo, string emailFrom)
        {
            return Db.Database.EMS_WORKFLOW_EMAILS.Count(a => a.EMAILTO == emailTo && a.EMAILFROM == emailFrom);
        }

        void DeleteNotifications(string emailTo, string emailFrom)
        {
            var emailMessage = Db.Database.EMS_WORKFLOW_EMAILS.FirstOrDefault(x => x.EMAILFROM == emailFrom);
            if (emailMessage != null)
            {
                var p1 = new OracleParameter("emailto", emailTo);
                var p2 = new OracleParameter("emailto", emailFrom);

                var parameters = new object[] { p1, p2 };
                Db.Database.Database.ExecuteSqlCommand("DELETE FROM EMS_WORKFLOW_EMAIL WHERE EMAILTO = :emailto AND EMAILFROM = :emailfrom", parameters);
            }
        }
    }
}
