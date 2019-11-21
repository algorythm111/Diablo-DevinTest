using System;

namespace EM.DTO.Orders
{
    public class FixOrderDto
    {
        public decimal FIXORDERID { get; set; }
        public string TRANSACTIONTYPEID { get; set; }
        public string TRANSACTIONID { get; set; }
        public DateTime? TRANSACTIONDATETIME { get; set; }
        public decimal? COMPANYID { get; set; }
        public string STATUS { get; set; }
        public string SESSIONID { get; set; }
        public string ACCOUNTNUMBER { get; set; }
        public string ACTION { get; set; }
        public string TICKERSYMBOL { get; set; }
        public decimal SHAREQUANTITY { get; set; }
        public decimal FILLEDQUANTITY { get; set; }
        public decimal? PRICE { get; set; }
        public string BROKERSTATUS { get; set; }
        public string STATUSMESSAGE { get; set; }
        public decimal? BROKERID { get; set; }
        public string BROKERNAME { get; set; }
        public decimal? ADVISORID { get; set; }
        public string ADVISORNAME { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public DateTime? EXPIRATIONDATE { get; set; }
        public decimal? LIMITPRICE { get; set; }
        public string FIXMESSAGETYPE { get; set; }
        public decimal ORDERTYPE { get; set; }
        public decimal SIDE { get; set; }
        public decimal? TIMEINFORCE { get; set; }
        public string BROKERORDERID { get; set; }
        public decimal? ORIGINALFIXORDERID { get; set; }
        public string BROKERTEXT { get; set; }
        public decimal? CANCELLATIONREASONID { get; set; }
        public decimal? ORDERID { get; set; }
        public decimal PARTIALFILLEDQUANTITY { get; set; }
        public decimal? PARTIALFILLFIRSTFIXORDERID { get; set; }
    }
}