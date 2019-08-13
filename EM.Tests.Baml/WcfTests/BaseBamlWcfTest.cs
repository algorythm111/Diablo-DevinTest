using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.ESPP;
using EM.Tests.Baml.RetrieveMerrillInfoReference;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using NUnit.Framework;

namespace EM.Tests.Baml.WcfTests
{
    public class BaseBamlWcfTest : BaseEmTest
    {
        private const int CertentAutomationCompanyId = 664690;
        protected const int SecurityId = 582063;
        protected const string Channel = "Web";
        protected const string PlanName = "Primary ESPP Plan";

        protected string ClientCompanyId;
        protected ESPPPlan PrimaryEsppPlan { get; private set; }

        protected RetrieveMerrillInfoClient bamlClient;

        public BaseBamlWcfTest() : base(CertentAutomationCompanyId)
        {
            var binding = new WSHttpBinding(EnvironmentManager.Instance.TestingEnvironment.BindingConfiguration);
            var endpointAddress = new EndpointAddress(EnvironmentManager.Instance.TestingEnvironment.EndpointAddress);
            bamlClient = new RetrieveMerrillInfoClient(binding, endpointAddress);
        }

        [OneTimeSetUp]
        public void BaseBamlWcfTestOneTimeSetUp()
        {
            var company = ApiClient.GetCompany(CompanyId);
            ClientCompanyId = company.ClientCompanyId;

            var planId = EsppApiClient.GetEsppPlanList().Single(x => x.PlanName == PlanName).Id;
            PrimaryEsppPlan = EsppApiClient.GetEsppPlan(planId);
        }

        [TearDown]
        public void BaseBamlWcfTestTearDown()
        {
            if (Failure)
                SaveParticipantIntegrationLogs(GetLogFileName(TestContext.CurrentContext.Test.FullName, "partint.log"));
        }

        private void SaveParticipantIntegrationLogs(string fileName)
        {
            var logEntries = Db.GetParticipantIntegrationApiLogs(CurrentTestTimeElapsed);

            if (logEntries.Any())
            {
                Directory.CreateDirectory(Path.GetDirectoryName(fileName));
                File.WriteAllLines(fileName, logEntries.Select(x => x.ToString()));
                TestContext.AddTestAttachment(fileName);
            }
        }

        protected int NumericPortion(string s) => int.Parse(string.Join("", s.Where(char.IsDigit)));
    }
}
