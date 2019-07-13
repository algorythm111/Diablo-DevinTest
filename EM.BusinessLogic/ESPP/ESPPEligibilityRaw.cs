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
        public string EQUITYHOLDERCODE { get; set; }
        public int? EQUITYHOLDERID { get; set; }
        public decimal? ESPPCONTRIBUTIONGROUP { get; set; }
    }
}
