using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
//using Telerik.Web.UI;

namespace EM.BusinessLogic.CapControls.Common
{
    public class CurrencyHelper
    {
        //    public const string DefaultCurrencyName = "US Dollar - $";
            public const string DefaultCulture = "en-US";
        //    public const string DefaultISOCurrency = "USD";
        //    public const string DefaultCurrencySymbol = "$";
        //    public const string DefaultToken = "_";
        public void SetThreadCultureCurrency(ClientCurrency currency)
        {
            if (currency == null || string.IsNullOrEmpty(currency.Symbol))
                return;

            CultureInfo defaultCulture = GetCultureInfo(currency.Symbol);
            System.Threading.Thread.CurrentThread.CurrentCulture = defaultCulture;
            System.Threading.Thread.CurrentThread.CurrentUICulture = defaultCulture;
        }

        public static CultureInfo GetCultureInfo(string currencySymbol)
        {
            CultureInfo defaultCulture = new CultureInfo(DefaultCulture);
            defaultCulture.NumberFormat.CurrencySymbol = currencySymbol;
            return defaultCulture;
        }

        //    /// <summary>
        //    /// Takes a format string and replaces any replacment token symbol in that string with a specified
        //    /// client currency symbol.  If the currenySymbol matches the default, no replacement
        //    /// is made.
        //    public static string UpdateFormatString(string formatString, ClientCurrency currency, string replacementToken = DefaultToken)
        //    {
        //        if (currency == null)
        //            return formatString;

        //        return UpdateFormatString(formatString, currency.Symbol, replacementToken);
        //    }
        //    public static string UpdateFormatString(string formatString, string currencySymbol, string replacementToken = DefaultToken)
        //    {
        //        if (string.IsNullOrEmpty(formatString))
        //            return formatString;

        //        if (string.IsNullOrEmpty(replacementToken))
        //            replacementToken = DefaultToken;

        //        return formatString.Replace(replacementToken, currencySymbol);
        //    }
        //    public static string GetCurrencyStringValue(decimal value, int minDecimalPlaces, int maxDecimalPlaces)
        //    {
        //        int decimalCount = BitConverter.GetBytes(decimal.GetBits(value)[3])[2];
        //        if (decimalCount < minDecimalPlaces)
        //        {
        //            decimalCount = minDecimalPlaces;
        //        }
        //        else if (decimalCount > maxDecimalPlaces)
        //        {
        //            decimalCount = maxDecimalPlaces;
        //        }
        //        string format = "{0:C" + decimalCount.ToString() + "}";
        //        return string.Format(format, value);
        //    }
        //    public static int GetDoubleDecimalCount(double value, int minDecimalPlaces, int maxDecimalPlaces)
        //    {
        //        int decimalCount = 0;
        //        while (Math.Round(value, decimalCount) != value)
        //            decimalCount++;
        //        if (decimalCount < minDecimalPlaces)
        //        {
        //            decimalCount = minDecimalPlaces;
        //        }
        //        else if (decimalCount > maxDecimalPlaces)
        //        {
        //            decimalCount = maxDecimalPlaces;
        //        }
        //        return decimalCount;
        //    }

        //    public static void UpdateGridCurrency(RadGrid grid, ClientCurrency currency)
        //    {
        //        if (grid == null || currency == null)
        //            return;

        //        if (grid.MasterTableView.DetailTables.Count > 0)
        //        {
        //            foreach (GridTableView tv in grid.MasterTableView.DetailTables)
        //                UpdateTableViews(tv, currency);
        //        }
        //        UpdateColumns(grid.Columns, currency);
        //    }

        //    private static void UpdateTableViews(GridTableView tableView, ClientCurrency currency)
        //    {
        //        if (tableView == null || currency == null)
        //            return;

        //        if (tableView.DetailTables.Count > 0)
        //        {
        //            foreach (GridTableView tv in tableView.DetailTables)
        //                UpdateTableViews(tv, currency);
        //        }
        //        UpdateColumns(tableView.Columns, currency);
        //    }

        //    private static void UpdateColumns(GridColumnCollection columns, ClientCurrency currency)
        //    {
        //        foreach (GridBoundColumn bc in columns.OfType<GridBoundColumn>())
        //        {
        //            if (!string.IsNullOrEmpty(bc.DataFormatString))
        //                bc.DataFormatString = UpdateFormatString(bc.DataFormatString, currency);
        //        } //foreach
        //    } //UpdateColumns

        //    public static List<ClientCurrency> GetCurrencyList(bool inUI)
        //    {
        //        List<ClientCurrency> lstCurrencies = new List<ClientCurrency>();
        //        Dictionary<string, object> paramList = new Dictionary<string, object>();
        //        paramList.Add("@bInUI", inUI);
        //        DataTable results = (new DataAccess()).ReturnRecordset("spGetCurrencies", paramList);
        //        foreach (DataRow dr in results.Rows)
        //        {
        //            lstCurrencies.Add(new ClientCurrency(dr));
        //        }
        //        return lstCurrencies;
        //    }
    } //class

} //namespace