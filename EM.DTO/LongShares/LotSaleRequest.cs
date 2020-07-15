using EM.DTO.Orders;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;

namespace EM.DTO.LongShares
{
    public class LotSaleRequestDto
    {
        public decimal? limitPrice { get; set; }
        [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
        public SaleOrderType orderType { get; set; }
        public IEnumerable<LotSaleRequest> lotShareSales { get; set; }
        public int? equityHolderId { get; set; }
        public DateTime? saleDateOverride { get; set; }
    }

    public class LotSaleRequest
    {
        public int lotId { get; set; }
        public decimal numOfShares { get; set; }
        public decimal? salePriceOverride { get; set; }
    }
}
