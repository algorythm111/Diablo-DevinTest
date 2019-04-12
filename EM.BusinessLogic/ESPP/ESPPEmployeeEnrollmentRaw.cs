using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEmployeeEnrollmentRaw
    {
        public DateTime ASOFDATE { get; set; }
        public decimal ENROLLMENTID { get; set; }
        public decimal ENROLLMENTPERIODID { get; set; }
        public string ENROLLMENTSTATUS { get; set; }
        public string ENROLLMENTTYPE { get; set; }
        public decimal EQUITYHOLDERID { get; set; }
        public decimal? FMVATGRANT { get; set; }
        public string FRACTIONREFUND { get; set; }
        public DateTime? GRANTDATE { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public decimal OFFERINGPERIODID { get; set; }
        public string ONLYDDREPORT { get; set; }
        public DateTime? ORIGINALENROLLDATE { get; set; }
        public string OVERLIMITREFUND { get; set; }
        public decimal? PURCHASEPERIODID { get; set; }
        public decimal? ROLLFWDFROMOP { get; set; }
        public decimal? ROLLFWDTOOP { get; set; }
        public decimal? SHAREPURCHASELIMIT { get; set; }
        public DateTime? SIGNEDDATE { get; set; }
        public string SYSENTRYSOURCE { get; set; }
        public DateTime? WITHDRAWDATE { get; set; }
    }
}
