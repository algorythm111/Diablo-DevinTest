using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Awards
{
    public class RestrictedAwardRepurchase : BaseEntity
    {
        public decimal ID { get; set; }
        public decimal RSAWARDID { get; set; }
        public DateTime? ASOFDATE { get; set; }
        public DateTime? REPURCHASEDATE { get; set; }
        public decimal? SHARESREPURCHASED { get; set; }
    }
}
