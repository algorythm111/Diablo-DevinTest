using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting
{
    [Table("EMS_PEER_GROUP_TICKERS")]
    public partial class EMS_PEER_GROUP_TICKERS
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public EMS_PEER_GROUP_TICKERS()
        {
            EMS_PEER_GROUP_PROFILE = new HashSet<EMS_PEER_GROUP_PROFILE>();
            EMS_PEER_GROUP_TICKER_PRICES = new HashSet<EMS_PEER_GROUP_TICKER_PRICES>();
            EMS_PEER_GRP_CALC_TICKERS = new HashSet<EMS_PEER_GRP_CALC_TICKERS>();
        }

        [Key]
        public decimal PEERGROUPTICKERID { get; set; }

        [Required]
        [StringLength(25)]
        public string TICKERSYMBOL { get; set; }

        [Required]
        [StringLength(250)]
        public string TICKERNAME { get; set; }

        [StringLength(20)]
        public string XIEXCHANGEID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_PEER_GROUP_PROFILE> EMS_PEER_GROUP_PROFILE { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_PEER_GROUP_TICKER_PRICES> EMS_PEER_GROUP_TICKER_PRICES { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_PEER_GRP_CALC_TICKERS> EMS_PEER_GRP_CALC_TICKERS { get; set; }
    }
}
