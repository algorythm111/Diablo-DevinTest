using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_COLUMN")]
    public partial class EMS_REPORT_COLUMN
    {
        [Key]
        [Column(Order = 0)]
        public decimal COLUMNID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(25)]
        public string REPORTCODE { get; set; }

        [StringLength(35)]
        public string SQLCOLUMNNAME { get; set; }

        [StringLength(100)]
        public string COLUMNHEADING { get; set; }

        [StringLength(1)]
        public string COLUMNALIGNMENTCODE { get; set; }

        public decimal? COLUMNORDER { get; set; }

        [StringLength(1)]
        public string SUBTOTALFLAG { get; set; }

        [StringLength(5)]
        public string COLUMNTYPECODE { get; set; }

        [StringLength(1)]
        public string DISPLAYINHEADER { get; set; }

        public decimal? CONTROLBREAKLEVEL { get; set; }

        [StringLength(1)]
        public string PAGEBREAK { get; set; }
    
        [StringLength(1)]
        public string PAGEBREAKBEFOREVALUE { get; set; }

        [StringLength(5)]
        public string SORTORDER { get; set; }

        [StringLength(1)]
        public string DONTPRINTREPEATINGVALUES { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [Required]
        [StringLength(1)]
        public string SHOWONREPORT { get; set; }

        [StringLength(256)]
        public string LINKURL { get; set; }

        [StringLength(256)]
        public string LINKURLPARAM { get; set; }

        [StringLength(256)]
        public string LINKURLXMLPARAM { get; set; }

        [StringLength(1)]
        public string AUTOADJUSTDECIMALPLACES { get; set; }

        [StringLength(1)]
        public string HIDEINBUILDER { get; set; }

        [Key]
        [Column(Order = 3)]
        public decimal CONTEXT { get; set; }

        [Key]
        [Column(Order = 4)]
        public decimal ROLEID { get; set; }

        [Key]
        [Column(Order = 5)]
        public decimal USERID { get; set; }

        public decimal? DONTPRINTREPEATINGVALUESKEY { get; set; }

        [StringLength(1)]
        public string USEFRACTIONALSHAREPRECISION { get; set; }
        public decimal? FEATUREID { get; set; }
        [StringLength(100)]
        public string COMPANYFLAG { get; set; }
        public decimal? CSVCOLUMNORDER { get; set; }

        public virtual EMS_REPORT EMS_REPORT { get; set; }
    }
}
