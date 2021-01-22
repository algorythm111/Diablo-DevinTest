using EM.Entities.Equityholders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Preclearance
{
    [Table("EMS_PRECLEARANCE_REQUEST")]
    public class PRECLEARANCE_REQUEST
    {
        [Key]
        public decimal PRECLEARANCEID { get; set; }
        public decimal? EQUITYHOLDERID { get; set; }
        public decimal? GRANTID { get; set; }
        public decimal? LOTID { get; set; }
        public decimal? SHARESREQUESTED { get; set; }
        public DateTime? TRANSACTBYDATE { get; set; }
        public decimal? SHARESAPPROVED { get; set; }
        public decimal? SHARESREMAINING { get; set; }
        public string STATUS { get; set; }
        public string APPROVERCOMMENTS { get; set; }
        public DateTime? CREATEDATE { get; set; }
        public DateTime? APPROVEDENDDATE { get; set; }
        public DateTime? PRECLEARANCEENDDATE { get; set; }
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER {get;set;}
    }
}
