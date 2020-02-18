using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.Entities.Repositories;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    
    public class ESPPEquityholderPayrollDataRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppPayrollDataList()
        {
            int companyid = 106371;
            var payrollDataList = EsppEquityholderPayrollDataRepository.GetEsppEquityholderPayrollDataList(companyid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteEsppForfeitureExpPercent()
        {
            int payrollDataId = 62866;
            
            EsppEquityholderPayrollDataRepository.DeleteEsppEquityholderPayrollData(payrollDataId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveEsppForfeiturePct()
        {
            int payrollDataId = 62874;
            ESPPEquityholderPayrollData pd = new ESPPEquityholderPayrollData();
            pd = EsppEquityholderPayrollDataRepository.GetEsppEquityholderPayrollData( payrollDataId);
            pd.AnnualSalary = 250000;
            pd.PayPeriodFrequency = ESPPEquityholderPayPeriod.BiWeekly;
            EsppEquityholderPayrollDataRepository.SaveEsppEquityholderPayrollData(0, pd);
        }
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEqutiyholderList()
        {
            int companyid = 106371;
            var esppPlans = EsppEquityholderPayrollDataRepository.GetEquityholderList(companyid,"");
        }
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void TestSp()
        {
            
            var t = EsppEquityholderPayrollDataRepository.GetPayrollDataWithPaging(139537, 20, 2,  null, "annualSalary", false);
            foreach (var i in t)
            {
                Console.WriteLine(i.EquityholderCode);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppEquityholderPayrollDataByEquityHolderIdTest()
        {
            int companyId = 151859;
            int equityHolderId = 3092057;
            var payrollData = EsppEquityholderPayrollDataRepository.GetEsppEquityholderPayrollDataByEquityHolderId(companyId, equityHolderId);
            Assert.NotNull(payrollData);
            Assert.True(payrollData.AnnualSalary > 0);
        }
    }
}
