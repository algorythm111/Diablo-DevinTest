using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Awards
{
    public class RestrictedAwardRepurchase : BaseEntity
    {
        public decimal RsAwardId { get; set; }
        public DateTime? AsOfDate { get; set; }
        public DateTime? RepurchaseDate { get; set; }
        public decimal? SharesRepurchased { get; set; }
        public DateTime? VestDate { get; set; }
        public decimal? RepurchasePrice { get; set; }
    }
}
