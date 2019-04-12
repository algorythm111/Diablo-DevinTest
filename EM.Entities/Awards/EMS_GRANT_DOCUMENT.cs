using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Awards
{
    [Table("EMS_GRANT_DOCUMENT")]
    public partial class EMS_GRANT_DOCUMENT
    {
        public decimal COMPANYID { get; set; }

        public decimal? GRANTID { get; set; }

        public decimal? RSAWARDID { get; set; }

        [Required]
        [StringLength(100)]
        public string CONTENTTYPE { get; set; }

        [Required]
        [StringLength(300)]
        public string FILENAME { get; set; }

        [Required]
        public byte[] DOCUMENT { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public decimal DOCID { get; set; }

        [Key]
        public decimal GRANTDOCID { get; set; }

        public decimal? EXERCISEID { get; set; }

        public string SIGNPAD { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }

        //public virtual EMS_PARTICIPANT_DOCUMENT EMS_PARTICIPANT_DOCUMENT { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
