using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Tests.Core.Db
{
    [Table("PARTINT_API_LOG")]
    public partial class PARTINT_API_LOG
    {
        [Key]
        [Index]
        [Required]
        public decimal ID { get; set; }

        [Required]
        public DateTime DATETIME { get; set; }

        [StringLength(100)]
        public string HOSTNAME { get; set; }

        [Required]
        [StringLength(50)]
        public string LOGLEVEL { get; set; }

        public decimal? CORRELATIONID { get; set; }

        [Required]
        [StringLength(256)]
        public string LOGGER { get; set; }

        [StringLength(4000)]
        public string MESSAGE { get; set; }

        [StringLength(4000)]
        public string EXCEPTION { get; set; }

        public override string ToString()
        {
            var result = $"[{HOSTNAME}] {DATETIME} {LOGLEVEL,-5} {LOGGER} - {MESSAGE}";

            if (!string.IsNullOrEmpty(EXCEPTION))
            {
                result += Environment.NewLine + EXCEPTION;
            }

            return result;
        }
    }
}
