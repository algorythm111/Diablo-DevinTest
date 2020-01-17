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
        [Trait("Category", "Integration Test")]
        public void GetEsppVolatilityRateList()
        {
            int companyid = 106371;
            var esppPlans = EsppVolatilityRateRepository.GetEsppVolatilityRates(companyid);
        }

        [Fact]
        [Trait("Category", "Integration Test")]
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
        [Trait("Category", "Integration Test")]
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
        [Trait("Category", "Integration Test")]
        public void GetEsppVolatilityRatedetail()
        {
            int companyid = 106371;
            int volatilityId = 52925;
            var forfeiturepct = EsppVolatilityRateRepository.GetEsppVolatilityRateDetail(companyid, volatilityId);
        }
    }
}
