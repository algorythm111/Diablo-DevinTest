using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;

namespace EM.Tests.DataGeneration
{
    public class SecurityGenerator
    {
        private readonly ISecuritiesRepository _securityRepo;

        public SecurityGenerator(ISecuritiesRepository securityRepo)
        {
            _securityRepo = securityRepo;
        }

        public Security GenerateSecurity(int companyId)
        {
            var security = new Security();
            security.SecurityName = "Test Security";
            security.GeneralBasis = GeneralBasis.Average;
            security.SecurityType = SecurityType.ConvertibleDebt;
            security.ConversionSecurityId = 8798;
            security.OriginalPrice = 100;
            security.PrinicipalSum = 10m;
            security.InterestRate = 2.2m;
            security.TermMonths = 3;
            security.IncludeInBrokerInterface = true;
            security.MarketPrices = GeneratePrices(DateTime.Now, 30);

            var result = _securityRepo.SaveSecurity(security, 0, 0, 0, false);
            security.Id = result.CreatedIds.First();


            return security;
        }

        private List<MarketPrice> GeneratePrices(DateTime endDate, int days)
        {
            var prices = new List<MarketPrice>();
            for (int i = days; i >= 0; i--)
            {
                var price = new MarketPrice();
                price.AveragePrice = 5;
                price.HighPrice = 9;
                price.LowPrice = 3;
                price.ClosePrice = 6;
                price.PriceDate = endDate.AddDays(i * -1);
                prices.Add(price);
            }
            return prices;
        }

        public void CleanupGeneratedData(int securityId, int companyId)
        {
            _securityRepo.DeleteSecurity(securityId, companyId);
        }
    }
}
