using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class LongSharesLot : ILongSharesLot
    {
        public int lotid { get; set; }
        public DateTime? lotdate { get; set; }
        public decimal numberofshares { get; set; }
        public decimal costbasis { get; set; }
        public string equityholdercode { get; set; }
        public string name { get; set; }
        public string securityname { get; set; }
        public decimal? securityid { get; set; }
        public decimal sharessold { get; set; }
        public string status { get; set; }
        public string sourceevent { get; set; }
        public string sourceid { get; set; }
        public string grantpricepaymentmethod { get; set; }
        public string taxpaymentmethod { get; set; }
        public decimal transferInPartner { get; set; }
        public decimal transferOutPartner { get; set; }
        public string granttype { get; set; }
        public decimal? purchasePeriodNumber { get; set; }
        public string offeringPeriodNumber { get; set; }
        public string grantNumber { get; set; }
        public string awardNumber { get; set; }
        public IEnumerable<LotTransaction> transactions { get; set; }
        public DateTime? availableSaleDate { get; set; }
        public DateTime? approvedEndDate { get; set; }
        public decimal? sharesApproved { get; set; }
        public bool PreClearanceLotExist { get; set; }
        public bool isInBatch { get; set; }

        #region calculated values
        public decimal sharesSoldOrTransfered { get; set; }
        public decimal availableshares { get; set; }
        public decimal sharesPending { get; set; }
        public DateTime? disqualifyingDispositionBeforeDate { get; set; }
        public bool? lotSalesInBlackout { get; set; }
        public decimal sharesBlocked { get; set; }
        #endregion
    }
}
