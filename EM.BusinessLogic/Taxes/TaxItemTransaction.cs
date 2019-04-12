using System.Collections.Generic;

namespace EM.BusinessLogic.Taxes
{
    public class TaxItemTransaction
    {
        public string TransactionTypeCode { get; set; }
        public string Description { get; set; }
        public List<TaxItem> TaxItems { get; set; }

        public TaxItemTransaction()
        {
            TaxItems = new List<TaxItem>();
        }
    }
}
