using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Awards;

namespace EM.Entities.Accounting
{
    [Table("EMS_RS_PERFHYBRID_SCHEDULE")]
    public partial class EMS_RS_PERFHYBRID_SCHEDULE
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal ID { get; set; }
        public decimal PERFSCHEDULEID { get; set; }

        public decimal PARENTPERFSCHEDULEID { get; set; }
        public decimal CYCLENUMBER { get; set; }
        public System.DateTime CYCLESTARTDATE { get; set; }
    }
}
