using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;
using EM.Entities.Lookups;
using EM.Entities.Securities;

namespace EM.Entities.Awards
{
    [Table("BS__EMS_WARRANT")]
    public partial class BS__EMS_WARRANT
    {
        public BS__EMS_WARRANT()
        {
            BS__EMS_SECURITY_ISSUE = new HashSet<BS__EMS_SECURITY_ISSUE>();
        }

        public decimal SECURITYID { get; set; }

        public decimal WARRANTNUMBER { get; set; }

        [Key]
        public decimal WARRANTID { get; set; }

        public decimal? NUMBEROFSHARES { get; set; }

        public DateTime? ISSUEDATE { get; set; }

        public DateTime? EXPIRATIONDATE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public DateTime? EXERCISEDATE { get; set; }

        [StringLength(1)]
        public string STATUS { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? SECURITYHOLDERCATEGORYID { get; set; }

        [StringLength(50)]
        public string SEARCHFIELD { get; set; }

        [StringLength(150)]
        public string REGISTEREDNAME { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        public decimal? SHAREPRICE { get; set; }

        public DateTime? CANCELLATIONDATE { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(250)]
        public string COMMENTS { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }

        public virtual ICollection<BS__EMS_SECURITY_ISSUE> BS__EMS_SECURITY_ISSUE { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
