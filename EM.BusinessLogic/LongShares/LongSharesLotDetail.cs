using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class LongSharesLotDetail : ILongSharesLot
    {
        public int lotid { get; set; }
        public DateTime? lotdate { get; set; }
        public decimal costbasis { get; set; }
        public string equityholdercode { get; set; }
        public string name { get; set; }
        public string securityname { get; set; }
        public string tdaaccount { get; set; }
        public decimal originalshares { get; set; }
        public decimal sharessold { get; set; }
        public string status { get; set; }
        public string sourceevent { get; set; }
        public string sourceid { get; set; }
        public string lotstatus { get; set; }
        public string salerestrictiontype { get; set; }
        public DateTime? salerestrictiondate { get; set; }
        public decimal transferInPartner { get; set; }
        public decimal transferOutPartner { get; set; }
        public decimal numberofshares { get; set; }
        public decimal? purchasePeriodNumber { get; set; }
        public string offeringPeriodNumber { get; set; }
        public string grantNumber { get; set; }
        public string awardNumber { get; set; }
        public int? offeringPeriodId { get; set; }
        public int? grantId { get; set; }
        public int? awardId { get; set; }
        public int? exerciseId { get; set; }
        public decimal? brokerId { get; set; }
        public decimal? equityHolderId { get; set; }
        public IEnumerable<LotTransaction> transactions { get; set; }
        public DateTime? availableSaleDate { get; set; }

        #region Calculated Shares
        public decimal sharesSoldOrTransfered { get; set; }
        public decimal availableshares { get; set; }
        public decimal sharesPending { get; set; }
        public decimal sharesBlocked { get; set; }
        #endregion
    }
}
