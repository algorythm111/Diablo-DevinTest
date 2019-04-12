using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Users
{
    public class EMS_VIEW_ROUTE_SECURITY
    {
        [Key]
        public decimal ROUTEID { get; set; }

        public string ROUTE { get; set; }

        public decimal ROLEID { get; set; }

        public string VISIBLE { get; set; }

        public string ISREADONLY { get; set; }
    }
}
