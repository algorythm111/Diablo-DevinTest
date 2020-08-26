using System;

namespace EM.BusinessLogic.LongShares
{
    public class LotTransaction
    {
        public DateTime dateCreated { get; set; }
        public decimal sharesRequested { get; set; }
        public decimal? sharesFilled { get; set; }
        public DateTime? dateFulfilled { get; set; }
        public decimal? salePrice { get; set; }
        public decimal transactionId { get; set; }
        public decimal? orderId { get; set; }
        public decimal? fixOrderId { get; set; }
        public string status { get; set; }
        public string type { get; set; }
        public string orderType { get; set; }
    }
}
