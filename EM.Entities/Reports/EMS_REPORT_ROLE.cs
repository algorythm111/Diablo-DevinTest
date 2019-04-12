//using System;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
//using EM.Entities.Users;

//namespace EM.Entities.Reports
//{
//    [Table("EMS_REPORT_ROLE")]
//    public partial class EMS_REPORT_ROLE
//    {
//        [Key]
//        [Column(Order = 0)]
//        [StringLength(25)]
//        public string REPORTCODE { get; set; }

//        [Key]
//        [Column(Order = 1)]
//        public decimal ROLEID { get; set; }

//        public DateTime? LASTMODDATETIME { get; set; }

//        public decimal? LASTMODUSERID { get; set; }

//        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }

//        public virtual EMS_REPORT EMS_REPORT { get; set; }
//    }
//}
