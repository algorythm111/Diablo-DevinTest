using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EM.BusinessLogic.ESPP;
using EM.Entities.Repositories;
using EM.Tests.Helpers;
using Xunit;


namespace EM.Tests.RepositoryTests
{
    public class EsppVolatilityRateTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppVolatilityRateList()
        {
            int companyid = 106371;
            var esppPlans = EsppVolatilityRateRepository.GetEsppVolatilityRates(companyid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteEsppVolatilityRate()
        {
            try
            {

            
            int volatilityId = 81;
            EsppVolatilityRateRepository.DeleteEsppVolatilityRate(volatilityId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppVolatilityRate()
        {
            int companyid = 106371;
            int volatilityId = 81;
            var forfeiturepct = EsppVolatilityRateRepository.GetEsppVolatilityRate(companyid, volatilityId);
        }

        //[Fact]
        public void SaveEsppVolatilityRate(int companyId, int userid, int forfeitureId)
        {
            var forfeiturePct = EsppVolatilityRateRepository.GetEsppVolatilityRate(companyId, forfeitureId);
            EsppVolatilityRateRepository.SaveEsppVolatilityRate(companyId, userid, forfeiturePct);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppVolatilityRatedetail()
        {
            int companyid = 106371;
            int volatilityId = 52925;
            var forfeiturepct = EsppVolatilityRateRepository.GetEsppVolatilityRateDetail(companyid, volatilityId);
        }
    }
}
