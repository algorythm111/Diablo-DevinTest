using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_EVENT_PERFORMANCE_MONITOR")]
    public partial class EMS_EVENT_PERFORMANCE_MONITOR
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(256)]
        public string SESSIONID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(100)]
        public string EVENTNAME { get; set; }

        [StringLength(50)]
        public string OBJECTNAME { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime EVENTTIMESTAMP { get; set; }

        [StringLength(3000)]
        public string CONDITIONS { get; set; }

        public decimal? USERID { get; set; }

        [StringLength(256)]
        public string REPORTGUID { get; set; }
    }
}
