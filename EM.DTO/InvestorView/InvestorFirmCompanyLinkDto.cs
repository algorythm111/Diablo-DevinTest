using System;

namespace EM.DTO.InvestorView
{
    public class InvestorFirmCompanyLinkDto
    {
        public string    CompanyName         { get; set; }
        public string    InvestorCompanyName { get; set; }
        public string    InvestorFirmName    { get; set; }
        public DateTime  LinkCreated         { get; set; }
        public string    LinkCreatedBy       { get; set; }
        public DateTime? LinkModified        { get; set; }
        public string    LinkModifiedBy      { get; set; }
        public string    Status              { get; set; }
    }
}