using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Users;

namespace EM.Entities.Reports
{
    [Table("EMS_EMPLOYEE_FORM_TO_ROLE")]
    public partial class EMS_EMPLOYEE_FORM_TO_ROLE
    {
        [Key]
        [Column(Order = 0)]
        public decimal EMPLOYEEFORMID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal ROLEID { get; set; }
    }
}
