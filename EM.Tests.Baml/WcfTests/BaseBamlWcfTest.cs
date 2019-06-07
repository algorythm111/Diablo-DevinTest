using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.ESPP;
using EM.Tests.Baml.RetrieveMerrillInfoReference;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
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

        protected int NumericPortion(string s) => int.Parse(string.Join("", s.Where(char.IsDigit)));
    }
}
