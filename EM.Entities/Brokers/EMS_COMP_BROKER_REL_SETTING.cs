using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_COMP_BROKER_REL_SETTING")]
    public partial class EMS_COMP_BROKER_REL_SETTING
    {
        [Key]
        public decimal COMPANYBROKERRELSETTINGID { get; set; }

        public decimal? COMPANYBROKERID { get; set; }

        public decimal BROKERPARTICIPANTGROUPID { get; set; }

        [Required]
        [StringLength(1)]
        public string DEFAULTBROKER { get; set; }

        [Required]
        [StringLength(1)]
        public string FIXTRANSACTIONBROKER { get; set; }

        [Required]
        [StringLength(1)]
        public string FAFACILITATESSDSEXERCISE { get; set; }

        [Required]
        [StringLength(1)]
        public string FAFACILITATESNONSDSEXERCISE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string CSRFACILITATESSDSEXERCISE { get; set; }

        [StringLength(1)]
        public string CSRFACILITATESNONSDSEXERCISE { get; set; }

        public virtual EMS_BROKER_PART_GROUP EMS_BROKER_PART_GROUP { get; set; }

        public virtual EMS_COMPANY_BROKER EMS_COMPANY_BROKER { get; set; }
    }
}
