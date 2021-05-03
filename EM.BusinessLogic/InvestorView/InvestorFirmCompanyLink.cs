using System;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.InvestorView
{
    public class InvestorFirmCompanyLink : BaseEntity
    {
        public int            CompanyId           { get; set; }
        public string         CompanyName         { get; set; }
        public int            InvestorCompanyId   { get; set; }
        public string         InvestorCompanyName { get; set; }
        public int            InvestorFirmId      { get; set; }
        public string         InvestorFirmName    { get; set; }
        public DateTime       LinkCreated         { get; set; }
        public string         LinkCreatedBy       { get; set; }
        public DateTime?      LinkModified        { get; set; }
        public string         LinkModifiedBy      { get; set; }
        public LinkStatusType Status              { get; set; }
    }
}