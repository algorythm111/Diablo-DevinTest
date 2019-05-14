using EM.BusinessLogic.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Db;

namespace EM.Tests.UI.Portal2
{
    public class Portal2 : BasePortal2Test
    {
        [TestCase("JALLEN57")] // ABCC Sample Company
        [TestCase("AVEERS")]   // QA-Diablo Automation Company
        [TestCase("AADAMS4")]  // Z-Corporation
        [TestCase("bblock4")]  // AAA Demo Company
        [TestCase("DLAFORET")] // Upland Software, Inc.
        public void LoginAs(string loginId)
        {
            var password = Db.GetPassword(loginId);
            var user = Db.ActivateUser(loginId);
            var equityHolder = Db.Database.EMS_EQUITYHOLDERS.Single(x => x.USERID == user.USERID);
            var page = new Pages(Driver, loginId, password, equityHolder.EQUITYHOLDERCODE);

            log.Info($"loginId = {loginId}, passwd = {password}, userId = {user.USERID}, equityHolderCode = {equityHolder.EQUITYHOLDERCODE}");

            page.Dashboard.Load();
            Assert.That(page.Secured.EquityHolderCode, Is.EqualTo(equityHolder.EQUITYHOLDERCODE));
            Assert.That(page.Secured.Name, Does.StartWith(equityHolder.FIRSTNAME).And.EndsWith(equityHolder.LASTNAME));

            page.Dashboard.NavBar.Logout();
        }

        [TestCase("Wizard", "JALLEN57")] // ABCC Sample Company
        [TestCase("Wizard", "AVEERS")]   // QA-Diablo Automation Company
        [TestCase("Wizard", "AADAMS4")]  // Z-Corporation
        [TestCase("Wizard", "bblock4")]  // AAA Demo Company
        [TestCase("Wizard", "DLAFORET")] // Upland Software, Inc.
        public void LoginAsCustomerServiceRep(string loginId, string proxyLoginId)
        {
            var password = Db.GetPassword(loginId);
            var user = Db.ActivateUser(loginId);
            var proxyUser = Db.ActivateUser(proxyLoginId);
            var proxyEquityHolder = Db.Database.EMS_EQUITYHOLDERS.Single(x => x.USERID == proxyUser.USERID);
            var proxyCompanyId = Db.Database.BS__EMS_COMPANY_ROLE_USERS.Single(x => x.USERID == proxyUser.USERID).COMPANYID;
            var page = new Pages(Driver, loginId, password, proxyEquityHolder.EQUITYHOLDERCODE, (int)RoleEnum.CSR_Read_Only, proxyCompanyId, proxyCompanyId, proxyEquityHolder.EQUITYHOLDERID);

            log.Info($"loginId = {loginId}, passwd = {password}, userId = {user.USERID}, proxyUserId = {proxyUser.USERID}, proxyEquityHolderCode = {proxyEquityHolder.EQUITYHOLDERCODE}, proxyCompanyId = {proxyCompanyId}");

            page.Dashboard.Load();
            Assert.That(page.Secured.EquityHolderCode, Is.EqualTo(proxyEquityHolder.EQUITYHOLDERCODE));
            Assert.That(page.Secured.Name, Does.StartWith(proxyEquityHolder.FIRSTNAME).And.EndsWith(proxyEquityHolder.LASTNAME));

            Assert.That(page.Dashboard.NavBar.ChangeRoleDisplayed);
            Assert.That(page.Dashboard.NavBar.ChangeParticipantDisplayed);

            page.Dashboard.NavBar.Logout();
        }
    }
}
