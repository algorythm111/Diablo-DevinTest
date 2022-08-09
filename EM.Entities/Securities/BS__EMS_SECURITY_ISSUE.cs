using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;
using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Lookups;
using EM.Entities.Plans;

namespace EM.Entities.Securities
{
    [Table("BS__EMS_SECURITY_ISSUE")]
    public partial class BS__EMS_SECURITY_ISSUE
    {
        public BS__EMS_SECURITY_ISSUE()
        {
            BS__EMS_SAR_EXERCISE = new HashSet<BS__EMS_SAR_EXERCISE>();
            EMS_LTEIP_AWARD_PAYOUT = new HashSet<EMS_LTEIP_AWARD_PAYOUT>();
            EMS_RSU_DEFERRAL = new HashSet<EMS_RSU_DEFERRAL>();
        }

        public decimal COMPANYID { get; set; }

        [Key]
        public decimal SECURITYISSUEID { get; set; }

        public decimal SECURITYID { get; set; }

        public decimal? NUMBEROFSHARES { get; set; }

        public decimal? EXERCISEID { get; set; }

        public decimal? SHAREPRICE { get; set; }

        public decimal? CERTIFICATENUMBER { get; set; }

        public DateTime? ISSUEDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        [StringLength(1)]
        public string STATUS { get; set; }

        [StringLength(1)]
        public string PREVIOUSSTATUS { get; set; }

        public DateTime? LASTSPLITDATE { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? WARRANTID { get; set; }

        [StringLength(1)]
        public string ISSUETYPECODE { get; set; }

        public decimal? TREASURYSHARES { get; set; }

        public decimal? COSTBASIS { get; set; }

        public DateTime? REPURCHASEDATE { get; set; }

        public decimal? REPURCHASEREFERENCEID { get; set; }

        public DateTime? TRANSFERDATE { get; set; }

        public decimal? TRANSFERREFERENCEID { get; set; }

        [StringLength(150)]
        public string REGISTEREDNAME { get; set; }

        public DateTime? CANCELLATIONDATE { get; set; }

        public decimal? CANCELLATIONREFERENCEID { get; set; }

        [StringLength(50)]
        public string SEARCHFIELD { get; set; }

        public decimal? SECURITYHOLDERCATEGORYID { get; set; }

        public decimal? VESTINGTEMPLATEID { get; set; }

        public decimal? VESTINGSCHEDULEID { get; set; }

        public DateTime? VESTINGSTARTDATE { get; set; }

        public decimal? VARIABLEOPTIONSCHEDID { get; set; }

        [StringLength(1)]
        public string TAKEN83BELECTION { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        public decimal? RSAWARDID { get; set; }

        public decimal? RSCANCELLATIONID { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? DIVIDENDXACTID { get; set; }

        [StringLength(250)]
        public string COMMENTS { get; set; }

        public decimal? CERTIFICATELOCATIONLOOKUPID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<BS__EMS_SAR_EXERCISE> BS__EMS_SAR_EXERCISE { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }

        public virtual ICollection<EMS_LTEIP_AWARD_PAYOUT> EMS_LTEIP_AWARD_PAYOUT { get; set; }

        public virtual ICollection<EMS_RSU_DEFERRAL> EMS_RSU_DEFERRAL { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual EMS_DIVIDEND_TRANSACT EMS_DIVIDEND_TRANSACT { get; set; }

        public virtual BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        public virtual BS__EMS_WARRANT BS__EMS_WARRANT { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }

        public virtual BS__LOOKUP_VALUE CERTIFICATELOCATION { get; set; }
    }
}
