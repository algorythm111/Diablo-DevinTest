using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.TestBase;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Factory
{
    public static class SecurityFactory
    {
        //public static Security CreateSecurity(int companyId)
        //{
        //    var security = new Security();
        //    security.SecurityName = StaticRandom.GetString();
        //    security.TickerSymbol = PublicSecurityCode.StarwoodPropertyTrust.TickerSymbol;
        //    security.ISIN = PublicSecurityCode.StarwoodPropertyTrust.ISIN;
        //    security.GeneralBasis = GeneralBasis.Average;
        //    security.SecurityType = SecurityType.CommonStock;
        //    security.CompanyId = companyId;
        //    security.OriginalPrice = 100;
        //    security.PrinicipalSum = 10m;
        //    security.InterestRate = 2.2m;
        //    security.TermMonths = 3;
        //    security.IncludeInBrokerInterface = false;
        //    security.MarketPrices = CreateMarketPrices(DateTime.Today, 30);
        //    security.DateCreated = DateTime.Now.AddYears(-3);
        //    return security;
        //}

        public static Security CreateSecurity(int companyId, SecurityType securityType = SecurityType.CommonStock, string securityName = null)
        {
            var security = new Security();
            security.CompanyId = companyId;
            security.SecurityType = securityType;

            security.SecurityName = securityName ?? StaticRandom.GetString();
            //security.TickerSymbol = PublicSecurityCode.StarwoodPropertyTrust.TickerSymbol;
            //security.ISIN = PublicSecurityCode.StarwoodPropertyTrust.ISIN;
            security.OriginalPrice = 100;
            security.GeneralBasis = GeneralBasis.Average;
            if (securityType == SecurityType.ConvertibleDebt)
                security.ConversionSecurityId = 8798;
            security.PrinicipalSum = 10m;
            security.InterestRate = 2.2m;
            security.TermMonths = 3;
            security.IncludeInBrokerInterface = false;
            security.MarketPrices = CreateMarketPrices(DateTime.Today, 30);
            security.DateCreated = DateTime.Now.AddYears(-3);

            return security;
        }

        public static MarketPrice CreateMarketPrice(DateTime priceDate, decimal highPrice, decimal lowPrice, decimal closePrice, decimal specialPrice)
        {
            return new MarketPrice()
            {
                HighPrice = highPrice,
                LowPrice = lowPrice,
                ClosePrice = closePrice,
                SpecialPrice = specialPrice,
                PriceDate = DateTime.SpecifyKind(priceDate, DateTimeKind.Unspecified),
            };
        }

        public static StockSplit CreateStockSplit(DateTime date)
        {
            var stockSplit = new StockSplit();
            stockSplit.SplitRecordDate = date;
            stockSplit.ConversionFactorPostSplit = 2;
            stockSplit.ConversionFactorPreSplit = 1;
            stockSplit.FractionalShareRounding = BusinessLogic.Plans.Enums.RoundingRule.Up;
            stockSplit.StockPriceRounding = BusinessLogic.Plans.Enums.RoundingRule.Up;
            stockSplit.PriceRoundingPrecision = 6;
            stockSplit.DeclarationDate = date;
            stockSplit.PayableDate = date;
            stockSplit.ExDate = date;
            return stockSplit;
        }

        public static List<MarketPrice> CreateMarketPrices(DateTime endDate, int daysBack, decimal priceValue = -1)
        {
            endDate = DateTime.SpecifyKind(endDate, DateTimeKind.Unspecified);

            var highPrice = priceValue > -1 ? priceValue : 9;
            var lowPrice = priceValue > -1 ? priceValue : 3;
            var closePrice = priceValue > -1 ? priceValue : 5;
            var specialPrice = priceValue > -1 ? priceValue : 4;

            var prices = new List<MarketPrice>();
            for (int i = daysBack; i >= 0; i--)
            {
                var price = new MarketPrice();
                price.HighPrice = highPrice;
                price.LowPrice = lowPrice;
                price.ClosePrice = closePrice;
                price.SpecialPrice = specialPrice;
                price.PriceDate = endDate.Date.AddDays(i * -1);
                prices.Add(price);
            }
            return prices;
        }

        public static List<MarketPrice> CreateRandomMarketPrices(DateTime startDate, DateTime endDate, int lowerBound = 10, int upperBound = 90)
        {
            startDate = DateTime.SpecifyKind(startDate, DateTimeKind.Unspecified);
            endDate = DateTime.SpecifyKind(endDate, DateTimeKind.Unspecified);

            var marketPrices = new List<MarketPrice>();
            var previousPrice = decimal.Round((lowerBound + upperBound) / 2);
            for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
            {
                var price = new MarketPrice();
                price.PriceDate = date;
                price.ClosePrice = Math.Max(lowerBound, Math.Min(upperBound, previousPrice + StaticRandom.GetInt(0, 5) - 2));
                price.LowPrice = Math.Max(lowerBound, Math.Min(upperBound, price.ClosePrice - StaticRandom.GetInt(0, 6)));
                price.HighPrice = Math.Max(lowerBound, Math.Min(upperBound, price.ClosePrice + StaticRandom.GetInt(0, 6)));
                price.SpecialPrice = StaticRandom.GetInt((int)price.LowPrice, (int)price.HighPrice + 1);
                marketPrices.Add(price);
                previousPrice = price.ClosePrice;
            }
            return marketPrices;
        }

        public static Security AddMarketPrices(this Security security, DateTime endDate, int daysBack, decimal priceValue = -1)
        {
            security.AddMarketPrices(CreateMarketPrices(endDate, daysBack, priceValue));
            return security;
        }

        public static Security AddMarketPrices(this Security security, IEnumerable<MarketPrice> marketPrices)
        {
            security.MarketPrices = security.MarketPrices.Where(x => !marketPrices.Any(y => y.PriceDate.Date == x.PriceDate.Date)).ToList();
            security.MarketPrices.AddRange(marketPrices);
            return security;
        }

        public static Security AddMarketPrice(this Security security, DateTime date, decimal price)
        {
            date = DateTime.SpecifyKind(date, DateTimeKind.Unspecified);

            var marketPrice = security.MarketPrices.Where(x => x.PriceDate.Date == date).FirstOrDefault();
            if (marketPrice == null)
            {
                security.MarketPrices.Add(new MarketPrice { PriceDate = date });
                marketPrice = security.MarketPrices.Last();
            }

            marketPrice.HighPrice = price;
            marketPrice.LowPrice = price;
            marketPrice.ClosePrice = price;
            marketPrice.SpecialPrice = price;

            return security;
        }

        public static Security AddStockSplit(this Security security)
        {
            var date = security.DateCreated.HasValue ? security.DateCreated.Value : DateTime.Today;
            var stockSplit = CreateStockSplit(date);
            security.StockSplits.Add(stockSplit);
            return security;
        }

        public static Security AddBlackoutPeriod(this Security security, DateTime? blackoutStart = null, DateTime? blackoutEnd = null)
        {
            var name = security.SecurityName;

            var start = blackoutStart ?? security.DateCreated ?? DateTime.Today;
            var end = blackoutEnd ?? start.AddDays(7);

            var blackoutPeriod = CreateBlackoutPeriod(name, start, end);
            security.BlackoutPeriods.Add(blackoutPeriod);
            return security;
        }

        public static BlackoutPeriod CreateBlackoutPeriod(string name, DateTime? blackoutStart = null, DateTime? blackoutEnd = null)
        {
            var blackoutPeriod = new BlackoutPeriod();
            blackoutPeriod.Name = name;
            blackoutPeriod.BlackoutStart = blackoutStart.HasValue ? blackoutStart.Value : new DateTime(1990, 1, 1);
            blackoutPeriod.BlackoutEnd = blackoutEnd.HasValue ? blackoutEnd.Value : new DateTime(2036, 1, 1);
            blackoutPeriod.BlackoutAssignment = new BlackoutAssignment { AllEquityHolders = true };
            blackoutPeriod.BlackoutMethods.Add(AwardPaymentMethod.SellAll);
            blackoutPeriod.BlackoutMethods.Add(AwardPaymentMethod.SellRemaining);
            blackoutPeriod.BlackoutMethods.Add(AwardPaymentMethod.SellToCover);
            blackoutPeriod.BlackoutMethods.Add(AwardPaymentMethod.StockSwap);
            blackoutPeriod.BlackoutMethods.Add(AwardPaymentMethod.WithholdToCover);
            blackoutPeriod.BlackoutMethods.Add(AwardPaymentMethod.CashCheck);
            blackoutPeriod.BlackoutMethods.Add(AwardPaymentMethod.FromAccount);
            blackoutPeriod.BlackoutMethods.Add(AwardPaymentMethod.PayrollWithholding);
            blackoutPeriod.BlackoutMethods.Add(AwardPaymentMethod.Loan);
            return blackoutPeriod;
        }

        // copy paste from SecuritySetup2

        public static Security CreateSecurity2(int CompanyId)
        {
            var secur = new Security()
            {
                SecurityName = StaticRandom.GetString(),

                GeneralBasis = GeneralBasis.Average,
                SecurityType = SecurityType.CommonStock,
                CompanyId = CompanyId,
                ConversionSecurityId = 8798,
                OriginalPrice = 15,
                PrinicipalSum = 10m,
                InterestRate = 2.2m,
                TermMonths = 12,
                IncludeInBrokerInterface = false,
                MarketPrices = GeneratePrices(DateTime.Today, 30),
            };
            return secur;
        }

        private static List<MarketPrice> GeneratePrices(DateTime endDate, int days)
        {
            endDate = DateTime.SpecifyKind(endDate, DateTimeKind.Unspecified);

            var prices = new List<MarketPrice>();
            for (int i = days; i >= 0; i--)
            {
                var price = new MarketPrice();
                price.HighPrice = 30;
                price.LowPrice = 10;
                price.ClosePrice = 25;
                price.SpecialPrice = 50;
                price.PriceDate = endDate.AddDays(i * -1);
                prices.Add(price);
            }
            return prices;
        }
    }
}
