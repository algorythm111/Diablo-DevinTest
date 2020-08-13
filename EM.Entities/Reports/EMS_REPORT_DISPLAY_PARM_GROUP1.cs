using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_DISPLAY_PARM_GROUP1")]
    public partial class EMS_REPORT_DISPLAY_PARM_GROUP1
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(25)]
        public string REPORTCODE { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal PARAMETERGROUPID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(400)]
        public string LABELNAME { get; set; }

        [StringLength(1)]
        public string TXTBOXREQUIRED { get; set; }

        [StringLength(400)]
        public string TXTBOXTYPE { get; set; }

        [StringLength(4000)]
        public string ITEMS { get; set; }

        [StringLength(4000)]
        public string KEYS { get; set; }

        [StringLength(4000)]
        public string SQL { get; set; }

        [StringLength(4000)]
        public string STOREDPROCEDURE { get; set; }

        [StringLength(1)]
        public string CHKBOXDEFAULT { get; set; }

        [StringLength(400)]
        public string CHKBOXVALUE { get; set; }

        [StringLength(400)]
        public string DDBOXSELECTED { get; set; }

        [StringLength(1)]
        public string DDBOXCASCADING { get; set; }

        [StringLength(400)]
        public string DDBOXCHILDID { get; set; }

        [StringLength(400)]
        public string DRFFROMLABEL { get; set; }

        [StringLength(400)]
        public string DRFTOLABEL { get; set; }

        [StringLength(400)]
        public string DRFFROMKEY { get; set; }

        [StringLength(400)]
        public string DRFTOKEY { get; set; }

        [StringLength(400)]
        public string DRFALLKEY { get; set; }

        [StringLength(1000)]
        public string SEARCHBOXDESCRIPTION { get; set; }

        public decimal? SORTORDER { get; set; }

        [StringLength(400)]
        public string SEARCHBOXFIELD { get; set; }

        [StringLength(1)]
        public string TXTBOXISRANGE { get; set; }

        [StringLength(400)]
        public string DDBOXPARENTID { get; set; }

        [StringLength(4000)]
        public string SELECTEDVALUESQL { get; set; }

        [StringLength(4000)]
        public string FILTERVISIBLESP { get; set; }

        public virtual EMS_REPORT EMS_REPORT { get; set; }

        //public virtual EMS_REPORT_COMPANY EMS_REPORT_COMPANY { get; set; }

        public virtual EMS_REPORT_PARAMETER_GROUP1 EMS_REPORT_PARAMETER_GROUP1 { get; set; }
    }
}
