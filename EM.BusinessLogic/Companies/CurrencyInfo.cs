using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EM.BusinessLogic.Companies
{
    public class CurrencyInfo
    {
        /// <summary>
        /// The three-character ISO 4217 currency symbol, e.g. USD, EUR, UAH, etc.
        /// </summary>
        public string IsoSymbol { get; set; }

        /// <summary>
        /// The name, in English, of the currency.
        /// </summary>
        public string EnglishName { get; set; }

        /// <summary>
        /// The currency symbol, e.g. $, €, ₴, etc.
        /// </summary>
        public string Symbol { get; set; }

        public CurrencyInfo() { }

        public CurrencyInfo(string IsoCurrencySymbol)
        {
            IsoSymbol = IsoCurrencySymbol;
        }

        private CurrencyInfo(RegionInfo regionInfo)
        {
            EnglishName = regionInfo.CurrencyEnglishName;
            IsoSymbol = regionInfo.ISOCurrencySymbol;
            Symbol = regionInfo.CurrencySymbol;
        }

        private static readonly IDictionary<string, CurrencyInfo> CurrencyInfos;

        static CurrencyInfo()
        {
            CurrencyInfos = CultureInfo
                .GetCultures(CultureTypes.AllCultures)
                .Where(x => !x.IsNeutralCulture)
                .Select(x =>
                {
                    try
                    {
                        return new RegionInfo(x.Name);
                    }
                    catch
                    {
                        return null;
                    }
                })
                .Where(x => x != null)
                .GroupBy(x => x.ISOCurrencySymbol)
                .ToDictionary(x => x.Key, x => new CurrencyInfo(x.First()));
        }

        public static CurrencyInfo FromIsoCurrencySymbol(string ISOCurrencySymbol)
        {
            if (CurrencyInfos.TryGetValue(ISOCurrencySymbol, out CurrencyInfo currencyInfo))
            {
                return currencyInfo;
            }

            return new CurrencyInfo(ISOCurrencySymbol);
        }
    }
}
