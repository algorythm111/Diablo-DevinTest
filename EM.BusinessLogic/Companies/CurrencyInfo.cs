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
        public string IsoSymbol { get; private set; }

        /// <summary>
        /// The name, in English, of the currency.
        /// </summary>
        public string EnglishName { get; private set; }

        /// <summary>
        /// The currency symbol, e.g. $, €, ₴, etc.
        /// </summary>
        public string Symbol { get; private set; }

        public CurrencyInfo() { }

        public CurrencyInfo(string IsoCurrencySymbol)
        {
            IsoSymbol = IsoCurrencySymbol;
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
                .ToDictionary(x => x.Key, x => new CurrencyInfo()
                {
                    EnglishName = x.First().CurrencyEnglishName,
                    IsoSymbol = x.First().ISOCurrencySymbol,
                    Symbol = x.First().CurrencySymbol,
                });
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
