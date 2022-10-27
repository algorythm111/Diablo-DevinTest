using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Equityholders;

namespace EM.Entities.Users
{
    [Table("BS__EMS_CONTACT_INFO")]
    public partial class BS__EMS_CONTACT_INFO
    {
        public BS__EMS_CONTACT_INFO()
        {
            BS__EMS_COMPANY = new HashSet<BS__EMS_COMPANY>();
            EMS_COMPANY_CONTACT = new HashSet<EMS_COMPANY_CONTACT>();
            BS__EMS_USER = new HashSet<BS__EMS_USER>();
            EMS_PARTICIPANT_ADVISOR = new HashSet<EMS_PARTICIPANT_ADVISOR>();
        }

        [Key]
        public decimal CONTACTINFOID { get; set; }

        public decimal? COMPANYID { get; set; }

        [StringLength(50)]
        public string FIRSTNAME { get; set; }

        [StringLength(50)]
        public string LASTNAME { get; set; }

        [StringLength(1)]
        public string MIDDLEINITIAL { get; set; }

        [StringLength(50)]
        public string FIRMNAME { get; set; }

        [StringLength(50)]
        public string ADDRESSLINE1 { get; set; }

        [StringLength(50)]
        public string ADDRESSLINE2 { get; set; }

        [StringLength(50)]
        public string CITY { get; set; }

        [StringLength(2)]
        public string STATE { get; set; }

        [StringLength(3)]
        public string COUNTRY { get; set; }

        [StringLength(9)]
        public string ZIPCODE { get; set; }

        [StringLength(15)]
        public string OFFICEPHONE { get; set; }

        [StringLength(15)]
        public string HOMEPHONE { get; set; }

        [StringLength(15)]
        public string CELLPHONE { get; set; }

        [StringLength(15)]
        public string FAXPHONE { get; set; }

        [StringLength(254)]
        public string EMAILADDRESS { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(50)]
        public string TITLE { get; set; }

        [StringLength(50)]
        public string PROFESSIONALDESIGNATION { get; set; }

        public virtual ICollection<BS__EMS_COMPANY> BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY1 { get; set; }

        public virtual ICollection<EMS_COMPANY_CONTACT> EMS_COMPANY_CONTACT { get; set; }

        public virtual ICollection<BS__EMS_USER> BS__EMS_USER { get; set; }

        public virtual ICollection<EMS_PARTICIPANT_ADVISOR> EMS_PARTICIPANT_ADVISOR { get; set; }
    }
}
