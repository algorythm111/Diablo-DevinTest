using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_PARAMETER_GROUP2")]
    public partial class EMS_REPORT_PARAMETER_GROUP2
    {
        [Key]
        [Column(Order = 0)]
        public decimal PARAMETERGROUPID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal ROLEID { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(10)]
        public string CONTEXT { get; set; }

        [Key]
        [Column(Order = 4)]
        public decimal USERID { get; set; }

        [Key]
        [Column(Order = 5)]
        public decimal GROUPID { get; set; }

        [Required]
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

        [StringLength(10)]
        public string FILTERSIZE { get; set; }

        [StringLength(1)]
        public string DEFAULTFILTER { get; set; }

        [StringLength(400)]
        public string DEFAULTVALUE { get; set; }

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

        public decimal? FEATUREID { get; set; }

        public virtual EMS_REPORT_PARAMETER_GROUP1 EMS_REPORT_PARAMETER_GROUP1 { get; set; }
    }
}
