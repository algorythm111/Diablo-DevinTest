using EM.BusinessLogic.CompanyContacts;
using EM.Entities.Companies;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Lookups;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.CompanyContacts
{
    public class COMPANY_CONTACT
    {
        [Key]
        [Column(Order = 0)]
        public decimal ID { get; set; }
        public decimal? CONTACTINFOID { get; set; }
        public decimal? EQUITYHOLDERID { get; set; }
        public decimal COMPANYID { get; set; }
        public decimal? JOBTITLELOOKUPVALUEID { get; set; }
        [StringLength(255)]
        public string COMPANYNAME { get; set; }
        [StringLength(1)]
        public string ISACTIVE { get; set; }
        public DateTime LASTMODIFIEDDATE { get; set; }

        public virtual BS__EMS_COMPANY Company { get; set; }
        public virtual BS__EMS_CONTACT_INFO ContactInfo { get; set; }
        public virtual EMS_EQUITYHOLDER EquityHolder { get; set; }
        public virtual BS__LOOKUP_VALUE JobTitleLookupValue { get; set; }
        public virtual ICollection<COMPANY_CONTACT_DISTGROUP> DistributionGroups { get; set; }
        public DocumentRecipientAuth DOCUMENTRECIPIENTAUTHID { get; internal set; }
        public virtual ICollection<DocumentPackageRecipientCompanyContact> DocumentPackageRecipentCompanyContacts { get; set; }
    }
}
