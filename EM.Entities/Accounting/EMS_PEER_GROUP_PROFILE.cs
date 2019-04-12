using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Accounting.Configurations;
using EM.Entities.Companies;

namespace EM.Entities.Accounting
{
    [Table("EMS_PEER_GROUP_PROFILE")]
    public partial class EMS_PEER_GROUP_PROFILE
    {
        [Key]
        public decimal PEERGROUPPROFILEID { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal PEERGROUPTICKERID { get; set; }

        public decimal TICKERWEIGHTINGPERCENT { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_PEER_GROUP_TICKERS EMS_PEER_GROUP_TICKERS { get; set; }
    }
}
