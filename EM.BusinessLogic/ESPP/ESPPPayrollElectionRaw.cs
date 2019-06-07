using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPPayrollElectionRaw
    {
        public DateTime ASOFDATE { get; set; }
        public decimal? CORRELATIONID { get; set; }
        public decimal? ELECTIONAMT { get; set; }
        public string ELECTIONTYPE { get; set; }
        public decimal ENROLLMENTID { get; set; }
        public decimal? ENROLLMENTPERIODID { get; set; }
        public string ENROLLMENTTYPE { get; set; }
        public decimal EQUITYHOLDERID { get; set; }
        public decimal ESPPPLANID { get; set; }
        public string ISDELETED { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public string MODIFICATION { get; set; }
        public string PERCENTORDOLLAR { get; set; }
        public string REFUND { get; set; }
        public decimal? REFUNDTXNID { get; set; }
        public string SUSPEND { get; set; }
        public string SYSENTRYSOURCE { get; set; }
        public string WITHDRAW { get; set; }
    }
}
