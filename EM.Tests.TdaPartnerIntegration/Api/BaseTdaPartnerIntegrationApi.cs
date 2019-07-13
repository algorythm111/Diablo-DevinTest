using System;
using EM.Tests.Core;
using NUnit.Framework;

namespace EM.Tests.TdaPartnerIntegration.Api
{
    public class BaseTdaPartnerIntegrationApi : BaseEmTest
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