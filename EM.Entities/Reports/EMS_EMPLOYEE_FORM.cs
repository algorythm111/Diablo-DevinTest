using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Users;

namespace EM.Entities.Reports
{
    [Table("EMS_EMPLOYEE_FORM")]
    public partial class EMS_EMPLOYEE_FORM
    {
        public EMS_EMPLOYEE_FORM()
        {
            BS__EMS_ROLE = new HashSet<BS__EMS_ROLE>();
        }

        [Key]
        public decimal EMPLOYEEFORMID { get; set; }

        [StringLength(50)]
        public string EMPLOYEEFORMDESCRIPTION { get; set; }

        public string EMPLOYEEFORM { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? COMPANYID { get; set; }

        public virtual ICollection<BS__EMS_ROLE> BS__EMS_ROLE { get; set; }
    }
}
