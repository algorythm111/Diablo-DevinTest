using EM.BusinessLogic.Users.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using log4net;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.TestBase
{
    /// <summary>
    /// Execute tests on a fresh company. Requires Database access.
    /// </summary>
    public abstract class BaseDiabloTempCompanyTest : BaseDiabloTest
    {
        private new static ILog log = LogManager.GetLogger(typeof(BaseDiabloTempCompanyTest));

        private readonly bool writeAccess;
        private readonly bool useNewUx;

        protected decimal UserId { get; }

        protected BaseDiabloTempCompanyTest()
            : this(LoginRole.StockOptionAdmin, true)
        {
        }

        protected BaseDiabloTempCompanyTest(LoginRole loginRole, bool writeAccess, bool useNewUx = true)
            : base(loginRole, writeAccess, new TemporaryCompany(CompanyFactory.CreateCompany(null, EnvironmentManager.Instance.IsBaml)))
        {
            this.writeAccess = writeAccess;
            this.useNewUx = useNewUx;

            UserId = Db.Database.BS__EMS_USERS.Single(x => x.LOGINID == Username.ToUpper()).USERID;
            AddCompanyRoleUser(LoginRole.StockOptionAdmin, UserId);
            AddCompanyRoleUser(LoginRole.ESPPPlanAdmin, UserId);

            if (Role != LoginRole.StockOptionAdmin && Role != LoginRole.ESPPPlanAdmin)
            {
                AddCompanyRoleUser(Role, UserId);
            }

            var companyEntry = Db.Database.BS__EMS_COMPANIES.First(x => x.COMPANYID == CompanyId);
            companyEntry.SFAS123REFFECTIVEDATE = new DateTime(2006, 1, 1);

            var companyRoleEntry = Db.Database.BS__EMS_COMPANY_ROLES.First(x => x.ROLEID == (int)Role && x.COMPANYID == CompanyId);
            companyRoleEntry.USENEWUX = useNewUx ? "Y" : "N";

            var companyExtendedEntry = Db.Database.EMS_COMPANY_EXTENDED.First(x => x.COMPANYID == CompanyId);
            companyExtendedEntry.PPTPORTALCHOICE = 2; // Use the new participant portal
            companyExtendedEntry.HIDEINTERACTIVE = "Y";

            Db.Database.SaveChanges();
        }

        [OneTimeSetUp]
        public void __baseDiabloTempCompanyTest_OneTimeSetUp()
        {
            // Temporary fix for a bug in $/EM/Features/FractionalShares: GetMaxPlanSharePrecision throws an exception when there are no plans in the company.
            // Commented out on Feb 27, 2019
            //BusinessLogic.Securities.Security security = SecurityFactory.CreateSecurity(CompanyId);
            //var securityId = ApiClient.CreateSecurity(security).CheckSuccess().CreatedId();
            //ApiClient.CreatePlan(PlanFactory.CreateStockIncentivePlan(CompanyId, securityId));
        }

        protected void AddCompanyRoleUser(LoginRole role, decimal userId)
        {
            log.Debug($"Adding {role} role for user {userId} for company {CompanyId}");

            if (!Db.Database.BS__EMS_USER_ROLES.Any(x => x.USERID == userId && x.ROLEID == (int)role))
            {
                Db.Database.BS__EMS_USER_ROLES.Add(new Entities.Users.BS__EMS_USER_ROLE()
                {
                    USERID = userId,
                    ROLEID = (int)role,
                    LASTMODDATETIME = DateTime.Now,
                });
            }
            Db.Database.SaveChanges();

            if (!Db.Database.BS__EMS_COMPANY_ROLES.Any(cr => cr.COMPANYID == CompanyId && cr.ROLEID == (int)role))
            {
                Db.Database.BS__EMS_COMPANY_ROLES.Add(new Entities.Companies.BS__EMS_COMPANY_ROLE
                {
                    COMPANYID = CompanyId,
                    ROLEID = (int)role,
                    USENEWUX = useNewUx ? "Y" : "N",
                });
            }

            if (!Db.Database.BS__EMS_COMPANY_ROLE_USERS.Any(cru => cru.COMPANYID == CompanyId && cru.ROLEID == (int)role && cru.USERID == userId))
            {
                Db.Database.BS__EMS_COMPANY_ROLE_USERS.Add(new Entities.Companies.BS__EMS_COMPANY_ROLE_USER
                {
                    USERID = userId,
                    ROLEID = (int)role,
                    COMPANYID = CompanyId,
                    SECURITYLEVEL = writeAccess ? (int)LegacySecurityLevel.ReadWrite : (int)LegacySecurityLevel.Read,
                });
            }
            Db.Database.SaveChanges();
        }
    }
}
