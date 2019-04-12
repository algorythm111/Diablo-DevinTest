using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Securities;

namespace EM.Entities.Awards
{
    [Table("BS__EMS_SAR")]
    public partial class BS__EMS_SAR
    {
        public BS__EMS_SAR()
        {
            BS__EMS_SAR_EXERCISE = new HashSet<BS__EMS_SAR_EXERCISE>();
        }

        [Key]
        public decimal SARID { get; set; }

        [StringLength(1)]
        public string SARTYPECODE { get; set; }

        public DateTime? GRANTDATE { get; set; }

        public decimal? SHARESGRANTED { get; set; }

        public decimal? BASEPRICE { get; set; }

        [StringLength(1)]
        public string USETARGET { get; set; }

        public decimal? TARGETPRICE { get; set; }

        [StringLength(1)]
        public string STATUS { get; set; }

        public decimal? VESTINGSCHEDULEID { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? VESTINGTEMPLATEID { get; set; }

        public DateTime? VESTINGSTARTDATE { get; set; }

        public decimal? GRANTID { get; set; }

        public decimal? SECURITYID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? VARIABLEOPTIONSCHEDID { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        [Required]
        [StringLength(25)]
        public string SARNUMBER { get; set; }

        public DateTime? CREATEDATE { get; set; }

        public decimal? STOCKOPTIONPLANID { get; set; }

        public DateTime? VESTINGSTOPDATE { get; set; }

        public decimal? FORFEITURERATE { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual ICollection<BS__EMS_SAR_EXERCISE> BS__EMS_SAR_EXERCISE { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }
    }
}
