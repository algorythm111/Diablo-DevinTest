using EM.BusinessLogic.Orders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Equityholders
{
    [Table("EMS_EQH_TAX_DISTRIBUTIONS")]
    public partial class EMS_EQH_TAX_DISTRIBUTION
    {
        [Key]
        public decimal ID { get; set; }

        public decimal EQUITYHOLDERID { get; set; }

        public DateTime DISTRIBUTIONDATE { get; set; }

        public decimal DISTRIBUTIONAMOUNT { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
