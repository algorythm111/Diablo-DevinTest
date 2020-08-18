using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class LongSharesLotPptDto
    {
        public int lotid { get; set; }
        public DateTime? lotdate { get; set; }
        public string sourceevent { get; set; }
        public string sourceid { get; set; }
        public decimal costbasis { get; set; }
        public decimal transferInPartner { get; set; }
        public decimal transferOutPartner { get; set; }
        public decimal numberofshares { get; set; }
        public decimal availableshares { get; set; }
        public decimal sharesSoldOrTransfered { get; set; }
        public string status { get; set; }
        public DateTime? availableSaleDate { get; set; }
        public decimal? sharesApproved { get; set; }
        public DateTime? approvedEndDate { get; set; }

        public decimal sharesBlocked { get; set; }
        public decimal estimatedGain { get; set; }
        public decimal estimatedProceeds { get; set; }
        public decimal sharesPending { get; set; }
        public DateTime? disqualifyingDispositionBeforeDate { get; set; }
        public bool? lotSalesInBlackout { get; set; }
    }
}
