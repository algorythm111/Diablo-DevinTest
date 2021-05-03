using System;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Users;

// ReSharper disable InconsistentNaming

namespace EM.Entities.InvestorView
{
    public class INV_FIRM_COMPANY_LINK
    {
        public decimal         COMPANYID            { get; set; }
        public int             ID                   { get; set; }
        public int             INVCOMPANYID         { get; set; }
        public int             INVFIRMID            { get; set; }
        public decimal         RECORDCREATEDBY      { get; set; }
        public DateTimeOffset  RECORDCREATIONDATE   { get; set; }
        public DateTimeOffset? RECORDLASTUPDATED    { get; set; }
        public decimal?        RECORDLASTMODIFIEDBY { get; set; }
        public string          STATUS               { get; set; }

        [ForeignKey("COMPANYID")]
        public virtual BS__EMS_COMPANY EMS_COMPANY { get; set; }

        [ForeignKey("INVCOMPANYID")]
        public virtual INV_COMPANY INV_COMPANY { get; set; }

        [ForeignKey("INVFIRMID")]
        public virtual INV_FIRM INV_FIRM { get; set; }

        [ForeignKey("RECORDLASTMODIFIEDBY")]
        public virtual BS__EMS_USER LASTMODIFIEDBY { get; set; }

        [ForeignKey("RECORDCREATEDBY")]
        public virtual BS__EMS_USER CREATEDBY { get; set; }
    }
}