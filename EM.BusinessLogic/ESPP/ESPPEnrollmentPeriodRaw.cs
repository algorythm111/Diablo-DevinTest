using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEnrollmentPeriodRaw
    {
        public decimal AUTH_BIRTHDATE { get; set; }
        public decimal AUTH_HIREDATE { get; set; }
        public decimal AUTH_LASTNAME { get; set; }
        public decimal AUTH_PARTICIPANTID { get; set; }
        public decimal AUTH_TAXID { get; set; }
        public decimal AUTHDATE1 { get; set; }
        public string AUTHDATE1DESCRIPTION { get; set; }
        public decimal AUTHDATE2 { get; set; }
        public string AUTHDATE2DESCRIPTION { get; set; }
        public decimal COMPANYID { get; set; }
        public string DESCRIPTION { get; set; }
        public DateTime ENROLLMENTBEGINDATE { get; set; }
        public DateTime ENROLLMENTENDDATE { get; set; }
        public decimal ENROLLMENTNUMBER { get; set; }
        public decimal ENROLLMENTPERIODID { get; set; }
        public string LASTDAYTIME { get; set; }
        public decimal OFFERINGPERIODID { get; set; }
        public string PREFIX { get; set; }
        public decimal? PURCHASEPERIODID { get; set; }
        public decimal USERDEFINED1 { get; set; }
        public string USERDEFINED1DESCRIPTION { get; set; }
        public decimal USERDEFINED2 { get; set; }
        public string USERDEFINED2DESCRIPTION { get; set; }
        public decimal USERDEFINED3 { get; set; }
        public string USERDEFINED3DESCRIPTION { get; set; }
        public decimal USERDEFINED4 { get; set; }
        public string USERDEFINED4DESCRIPTION { get; set; }
    }
}
