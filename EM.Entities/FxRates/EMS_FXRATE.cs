using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.BusinessLogic.FxRates.Enums;

namespace EM.Entities.FxRates
{
    [Table("EMS_FXRATE")]
    public partial class EMS_FXRATE
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal FXRATEID { get; set; }

        public DateTimeOffset CREATEDATE { get; set; }
        public DateTime ASOFDATE { get; set; }
        public DateTimeOffset STARTDATE { get; set; }
        public DateTimeOffset ENDDATE { get; set; }

        [StringLength(3)]
        public string CURRENCYCODE { get; set; }

        [StringLength(3)]
        public string TARGETCURRENCYCODE { get; set; }

        public decimal OPENRATE { get; set; }
        public decimal HIGHRATE { get; set; }
        public decimal LOWRATE { get; set; }
        public decimal CLOSERATE { get; set; }
        public decimal AVERAGERATE { get; set; }
        public FxRateProvider PROVIDER { get; set; }

    }
}