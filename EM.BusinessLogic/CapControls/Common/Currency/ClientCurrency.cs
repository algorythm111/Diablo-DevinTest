using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace EM.BusinessLogic.CapControls.Common
{
    [Serializable()]
    public class ClientCurrency
    {
        public int ClientId { get; set; }
        public int Id { get; set; }
        public string ISOCode { get; set; }
        public string Symbol { get; set; }
        public string Name { get; set; }
        public string FriendlyName { get; set; }
        public string DisplayName { get { return string.Format("{0} - {1}", Name, Symbol); } }
        public bool ShowFxRateWarning { get; set; }
        public ClientCurrency() { }
        public ClientCurrency(DataRow row)
        {
            if (DataAccess.IsColumnAvailable(row, "currencyId", true))
            {
                Id = Convert.ToInt32(row["currencyId"]);
                ISOCode = DataAccess.IsColumnAvailable(row, "ISOCode", true) ? row["ISOCode"].ToString() : String.Empty;
                Name = DataAccess.IsColumnAvailable(row, "currencyName", true) ? row["currencyName"].ToString() : String.Empty;
                Symbol = DataAccess.IsColumnAvailable(row, "symbol", true) ? row["symbol"].ToString() : ISOCode;
                FriendlyName = DataAccess.IsColumnAvailable(row, "friendlyName", true) ? row["friendlyName"].ToString() : Name;
                ShowFxRateWarning = DataAccess.IsColumnAvailable(row, "showFxRateWarning", true) ? Convert.ToBoolean(row["showFxRateWarning"]) : false;
            }
        }
    }
}