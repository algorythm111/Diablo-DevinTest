using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Views
{
    public class V_EMS_ALL_AWARDS_CALCS
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }
        [Key]
        [Column(Order = 1)]
        public decimal GRANTID { get; set; }
        public decimal? EQUITYHOLDERID { get; set; }
        public string GRANTTYPE { get; set; }
        public string ISEARLYEXERCISABLE { get; set; }
        public string GRANTNUMBER { get; set; }
        public string INBLACKOUT { get; set; }
        [StringLength(1)]
        public string ISBANKING { get; set; }

        public decimal? SHARESGRANTED { get; set; }
        public decimal? UNVESTED { get; set; }
        public decimal? VESTED { get; set; }
        public decimal? OUTSTANDING { get; set; }
        public decimal? EXERCISED { get; set; }
        public decimal? EXERCISEPENDING { get; set; }
        public decimal? EXERCISABLE { get; set; }
        public decimal? DEFERREDVESTED { get; set; }
        public decimal? SHARESCANCELLED { get; set; }
        public decimal? CURRENTFMV { get; set; }
        public decimal? TOTALEXERCISED { get; set; }
    }
}
