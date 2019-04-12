using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Users;
using EM.Entities.Companies;
using System.Data.Entity.Spatial;

namespace EM.Entities.Reports
{ 
    [Table("EMS_REPORT_COMPANY")]
    public partial class EMS_REPORT_COMPANY
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(25)]
        public string REPORTCODE { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal ROLEID { get; set; }

        public decimal USERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }

        public virtual EMS_REPORT EMS_REPORT { get; set; }

    }

}
