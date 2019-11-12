using System;

namespace EM.DTO.LongShares
{
    public class LongShareOrderDto
    {
        public int       LotId                     { get; set; }
        public DateTime  OrderDate                 { get; set; }
        public int       OrderId                   { get; set; }
        public int       RequestedShares           { get; set; }
        public DateTime? SaleDate                  { get; set; }
        public decimal   SalePrice                 { get; set; }
        public int       SharesFilled              { get; set; }
        public int       SharesRemainingToBeFilled { get; set; }
        public string    Status                    { get; set; }
        public string    Type                      { get; set; }
    }
}