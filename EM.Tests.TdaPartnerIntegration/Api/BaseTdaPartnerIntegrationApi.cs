using System;
using EM.Tests.Core;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.TdaPartnerIntegration.Api
{
    public class BaseTdaPartnerIntegrationApi : BaseWebDriverTest
    {
        protected const int TdaClientCompanyId = 152943;

        /// <summary>
        /// TDA Partner Integration API client
        /// </summary>
        protected TdaApiClient TdaApiClient => lazyTdaApiClient.Value;

        private Lazy<TdaApiClient> lazyTdaApiClient;

        protected BaseTdaPartnerIntegrationApi() : base(TdaClientCompanyId)
        {
        }


        [OneTimeSetUp]
        public void __baseTestTda_OneTimeSetUp()
        {
            lazyTdaApiClient = new Lazy<TdaApiClient>();
        }

        [OneTimeTearDown]
        public void __baseTestTda_OneTimeTearDown()
        {
            if (lazyTdaApiClient.IsValueCreated) lazyTdaApiClient.Value.Dispose();

            temporaryCompany?.Dispose();
        }
    }
}