using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEligibilityRaw
    {
        public decimal COMPANYID { get; set; }
        public DateTime? ELIGIBILITYDATE { get; set; }
        public decimal ELIGIBILITYID { get; set; }
        public decimal ELIGIBILITYSTATUS { get; set; }
        public decimal? ENROLLMENTNUMBER { get; set; }
        public decimal? ENROLLMENTPERIODID { get; set; }
        public string EQUITYHOLDERCODE { get; set; }
        public decimal? EQUITYHOLDERID { get; set; }
        public decimal? ESPPCONTRIBUTIONGROUP { get; set; }
        public decimal? OFFERINGPERIODID { get; set; }
    }
}
