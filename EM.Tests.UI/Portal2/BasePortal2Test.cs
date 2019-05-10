using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Users;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Globalization;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Portal2
{
    [Category(TestCategory.Unstable)]
    [Category("Portal2")]
    public abstract class BasePortal2Test : BaseWebDriverTest
    {
        protected EquityHolder EquityHolder => lazyEquityHolder.Value;
        protected UserAccount UserAccount => lazyUserAccount.Value;
        protected Pages Page => lazyPage.Value;
        protected EntityBin FixtureEntity => lazyFixtureEntityBin.Value;
        protected EntityBin TestEntity => lazyTestEntityBin.Value;

        private Lazy<EquityHolder> lazyEquityHolder;
        private Lazy<UserAccount> lazyUserAccount;
        private Lazy<Pages> lazyPage;
        private Lazy<EntityBin> lazyFixtureEntityBin;
        private Lazy<EntityBin> lazyTestEntityBin;

        /// <summary>
        /// Run tests on the existing company
        /// </summary>
        protected BasePortal2Test()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        /// <summary>
        /// Run tests on a fresh temporary company
        /// </summary>
        /// <param name="temporaryCompanyName"></param>
        protected BasePortal2Test(string temporaryCompanyName)
            : base(CreateTemporaryCompany(temporaryCompanyName))
        {
            var Username = EnvironmentManager.Instance.MultipleRolesRW.Name;
            var UserId = Db.Database.BS__EMS_USERS.Single(x => x.LOGINID == Username.ToUpper()).USERID;
            Db.AddCompanyRoleUser(CompanyId, (int)LoginRole.StockOptionAdmin, UserId);
            Db.AddCompanyRoleUser(CompanyId, (int)LoginRole.ESPPPlanAdmin, UserId);

            var companyExtendedEntry = Db.Database.EMS_COMPANY_EXTENDED.First(x => x.COMPANYID == CompanyId);
            companyExtendedEntry.PPTPORTALCHOICE = 2; // Use the new participant portal

            Db.Database.SaveChanges();
        }

        [OneTimeSetUp]
        public void BasePortal2Test_OneTimeSetUp()
        {
            lazyEquityHolder = new Lazy<EquityHolder>(CreateEquityHolder);
            lazyUserAccount = new Lazy<UserAccount>(CreateUserAccount);
            lazyPage = new Lazy<Pages>(CreatePages);

            lazyTestEntityBin = new Lazy<EntityBin>(() => CreateEntityBin(TestTemporaryEntities));
            lazyFixtureEntityBin = new Lazy<EntityBin>(() => CreateEntityBin(TestTemporaryEntities));

            CultureInfo.CurrentCulture = new CultureInfo("en-US", false);
        }

        private EquityHolder CreateEquityHolder()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            return equityHolder;
        }

        private UserAccount CreateUserAccount()
        {
            return FixtureTemporaryEntities.CreatePortalUser(EquityHolder);
        }

        private Pages CreatePages()
        {
            return new Pages(Driver, UserAccount.LoginId, UserAccount.Password, EquityHolder.EquityHolderCode);
        }

        private EntityBin CreateEntityBin(TemporaryEntities temporaryEntities)
        {
            return new EntityBin(temporaryEntities, CompanyId, Driver, Page.Secured);
        }

        private static TemporaryCompany CreateTemporaryCompany(string name)
        {
            var companyName = $"~{StaticRandom.GetString()}~{name}";
            Company company = CompanyFactory.CreateCompany(companyName, EnvironmentManager.Instance.IsBaml);
            return new TemporaryCompany(company);
        }
    }
}
