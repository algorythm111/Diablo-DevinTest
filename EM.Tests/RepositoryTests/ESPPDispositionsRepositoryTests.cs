using System;
using System.Linq;
using EM.Entities.Repositories;
using EM.Tests.DataGeneration;
using Xunit;
using EM.BusinessLogic.ESPP;
using System.Collections.Generic;

namespace EM.Tests.RepositoryTests
{
    public class ESPPDispositionsRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppDispositionsListforSeqNumber()
        {
            int companyid = 106371;

            var esppDispositions = EsppDispositionsRepository.GetEsppDispositions(companyid);

            Assert.Contains(esppDispositions, x => x.DispositionSequenceNumber == 2858);
            Assert.Contains(esppDispositions, x => x.DispositionSequenceNumber == 80452);
            Assert.DoesNotContain(esppDispositions, x => x.DispositionSequenceNumber == 1234);

        }

        
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppDisposition()
        {
            int companyId = 106371;
            int dispositionId = 4180;
            var esppDisposition = EsppDispositionsRepository.GetEsppDisposition(companyId, dispositionId);

            Assert.True(esppDisposition.DispositionSequenceNumber == 2858);
            Assert.True(esppDisposition.Shares == 100);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void IsMultiCurrencyEnabled()
        {
            int companyId = 111751;
            var isMultiCurrencyEnabled = EsppDispositionsRepository.IsMultiCurrencyEnabled(companyId);

            Assert.True(isMultiCurrencyEnabled);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppDispositionWithMultiCurrencyEnabled()
        {
            int companyId = 111751;
            int dispositionId = 1177410;
            string dispostionCurrency = "USD";
            var esppDisposition = EsppDispositionsRepository.GetEsppDisposition(companyId, dispositionId);

            Assert.True(esppDisposition.DispositionCurrency == dispostionCurrency);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPurchaseLots1()
        {
            int companyId = 106371;
            int eqhId = 542067;
            DateTime dispositionDt = DateTime.Now;
            int dispositionId = 4180;

            var lots = EsppDispositionsRepository.GetPurchaseLots(companyId, eqhId, dispositionDt, dispositionId);

            Assert.Equal(2, lots.Count);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPurchaseLots2()
        {
            int companyId = 106371;
            int eqhId = 542067;
            DateTime dispositionDt = DateTime.Now;
            int dispositionId = 70807;

            var lots = EsppDispositionsRepository.GetPurchaseLots(companyId, eqhId, dispositionDt, dispositionId);

            Assert.Empty(lots);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveDisposition()
        {
            int companyId = 106371;
            int dispositionId = 4180;
            int userId = 1;
            var esppDisposition = EsppDispositionsRepository.GetEsppDisposition(companyId, dispositionId);

            esppDisposition.Shares = 120;

            foreach (var lot in esppDisposition.DispositionPurchaseLots)
            {
                lot.LotShares = 60;
            }

            var result = EsppDispositionsRepository.SaveEsppDisposition(userId, esppDisposition);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveDispositionWithMultiCurrencyEnabled()
        {
            int companyId = 111751;
            int dispositionId = 1177410;
            int userId = 6694219;
            var esppDisposition = EsppDispositionsRepository.GetEsppDisposition(companyId, dispositionId);

            esppDisposition.Shares = 100;

            foreach (var lot in esppDisposition.DispositionPurchaseLots)
            {
                lot.LotShares = 50;
            }

            var result = EsppDispositionsRepository.SaveEsppDisposition(userId, esppDisposition);
            Assert.True(result.Successful);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppDispositionsByEquityHolderIdTest()
        {
            int companyid = 117012;
            int equityHolderId = 3115735;
            ESPPDisposition esppDisposition = null;
            ESPPDispositionPurchaseLot purchaseLot = null;
            var esppDispositions = EsppDispositionsRepository.GetEsppDispositionsByEquityHolderId(companyid, equityHolderId);
            if (esppDispositions != null)
            {
                esppDisposition = esppDispositions.FirstOrDefault(x => x.DispositionId == 56205);
                if (esppDisposition != null)
                {
                    purchaseLot = esppDisposition.DispositionPurchaseLots.FirstOrDefault(x => x.Id == esppDisposition.DispositionPurchaseLots.Max(y => y.Id));
                }
            }
            Assert.NotNull(esppDispositions);
            Assert.True(esppDispositions.Count > 0);
            Assert.NotNull(esppDisposition);
            Assert.NotNull(purchaseLot);
        }

        //TODO :  create the delete test
        public void DeleteEsppDisposition()
        {
            //var generator = new ESPPGenerator(EsppDispositionsRepository);
            //TODO:  create a disposition first and then test the delete on it. 
            //EsppDispositionsRepository.DeleteEsppDisposition(dispositionId);
        }
    }
}
