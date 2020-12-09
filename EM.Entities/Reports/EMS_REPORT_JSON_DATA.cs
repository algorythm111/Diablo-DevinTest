using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_JSON_DATA")]
    public class EMS_REPORT_JSON_DATA
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public string UUID { get; set; }
        public string JSON_DATA { get; set; }
    }
}
