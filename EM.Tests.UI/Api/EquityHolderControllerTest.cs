using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class EquityHolderControllerTest : BaseWebDriverTest
    {
        public EquityHolderControllerTest()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Test]
        public void Api_EquityHolderController_GetEquityholders()
        {
            var equityHolders = ApiClient.GetEquityHolders();
            Assert.That(equityHolders.Select(x => x.Id), Is.All.GreaterThan(0));
        }

        [Test]
        public void Api_EquityHolderController_GetEquityholder()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var receivedEquityHolder = ApiClient.GetEquityHolder(equityHolder.Id);
            Assert.That(receivedEquityHolder.Id, Is.EqualTo(equityHolder.Id));
            Assert.That(receivedEquityHolder.FirstName, Is.EqualTo(equityHolder.FirstName));
            Assert.That(receivedEquityHolder.LastName, Is.EqualTo(equityHolder.LastName));
        }

        [Test]
        public void Api_EquityHolderController_CreateEquityholder()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);

            try
            {
                var result = ApiClient.CreateEquityHolder(equityHolder).CheckSuccess();
                equityHolder.Id = result.CreatedIds.Single();
            }
            finally
            {
                if (equityHolder != null && equityHolder.Id > 0)
                {
                    ApiClient.DeleteEquityHolder(equityHolder.Id);
                }
            }
        }

        [Test]
        public void Api_EquityHolderController_DeleteEquityholder()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = ApiClient.CreateEquityHolder(equityHolder).CheckSuccess().CreatedIds.Single();

            ApiClient.DeleteEquityHolder(equityHolder.Id).CheckSuccess();

            var equityHolders = ApiClient.GetEquityHolders();
            Assert.That(equityHolders.Select(x => x.Id), Does.Not.Contain(equityHolder.Id));
        }

        [Test]
        public void Api_EquityHolderController_CreateAndDeleteEquityHolder()
        {
            string lastName = StaticRandom.GetString();
            EquityHolder equityHolder = new EquityHolder()
            {
                FirstName = "TestApiClient",
                LastName = lastName,
                EquityHolderCode = "TestApiClient_" + lastName,
                AsOfDate = new DateTime(2001, 1, 1)
            };
            equityHolder.EquityHolderCompanyInfo.HireDate = new DateTime(2001, 1, 1);
            var creationResult = ApiClient.CreateEquityHolder(equityHolder);
            Assert.True(creationResult.Successful);
            Assert.That(creationResult.CreatedIds, Has.Exactly(1).Items);

            EquityHolder receivedEquityHolder = ApiClient.GetEquityHolder(creationResult.CreatedEquityHolderId);
            Assert.That(receivedEquityHolder.FirstName, Is.EqualTo(equityHolder.FirstName));
            Assert.That(receivedEquityHolder.LastName, Is.EqualTo(equityHolder.LastName));
            Assert.That(receivedEquityHolder.EquityHolderCode, Is.EqualTo(equityHolder.EquityHolderCode));

            var names = ApiClient.GetEquityHolders().Select(s => s.EquityHolderCode);
            Assert.That(names, Does.Contain(equityHolder.EquityHolderCode));

            var id = creationResult.CreatedEquityHolderId;
            var deletionResult = ApiClient.DeleteEquityHolder(id);
            Assert.True(deletionResult.Successful);

            names = ApiClient.GetEquityHolders().Select(s => s.EquityHolderCode);
            Assert.That(names, Does.Not.Contain(equityHolder.EquityHolderCode));
        }
    }
}
