using System;

// ReSharper disable InconsistentNaming

namespace EM.Entities.InvestorView
{
    public class INV_VIEW_COMPANY_LINK
    {
        public decimal         COMPANYID           { get; set; }
        public int             ID                  { get; set; }
        public int             INVCOMPANYID        { get; set; }
        public int             INVFIRMID           { get; set; }
        public int             RECORDCREATEDBY     { get; set; }
        public DateTimeOffset  RECORDCREATIONDATE  { get; set; }
        public DateTimeOffset? RECORDLASTUPDATED   { get; set; }
        public int?            RECORDLASTUPDATEDBY { get; set; }
        public string          STATUS              { get; set; }
    }
}