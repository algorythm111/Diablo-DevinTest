using System.Collections.Generic;

namespace EM.DTO.Taxes
{
    public class TaxItemTransactionsDTO
    {
        public string TransactionTypeCode { get; set; }
        public string Description { get; set; }
        public List<TaxItemDTO> TaxItems { get; set; }

        public TaxItemTransactionsDTO()
        {
            TaxItems = new List<TaxItemDTO>();
        }
    }
}
