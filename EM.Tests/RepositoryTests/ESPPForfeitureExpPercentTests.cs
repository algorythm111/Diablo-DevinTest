using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EM.BusinessLogic.ESPP;
using EM.Entities.Repositories;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class ESPPForfeitureExpPercentTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppForfeitureList()
        {
            int companyid = 106371;
            var esppPlans = EsppForfeitureExpPercentRepository.GetEsppForfeitureExpPercents(companyid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteEsppForfeitureExpPercent()
        {
            int forfeitureId = 1102058;
            EsppForfeitureExpPercentRepository.DeleteEsppForfeitureExpPercent(forfeitureId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppForfeiturePct()
        {
            int companyId = 106371;
            int forfeitureId = 23022;
            var forfeiturepct = EsppForfeitureExpPercentRepository.GetEsppForfeitureExpPercent(companyId, forfeitureId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveEsppForfeiturePct()
        {
            int companyId = 106371;
            int forfeitureId = 1099865;
            int userId = 0;
            var forfeiturePct = EsppForfeitureExpPercentRepository.GetEsppForfeitureExpPercent(companyId, forfeitureId);
            forfeiturePct.Id = 0;
            forfeiturePct.AllPpMonths = "N";
            forfeiturePct.Ppmonths = 6;
            forfeiturePct.Asofdate = "12-dec-2016".ToDateTime();
            EsppForfeitureExpPercentRepository.SaveEsppForfeitureExpPercent(companyId, userId, forfeiturePct);
        }
    }
}
