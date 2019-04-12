using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Tests.UI.TestBase
{
    [Table("EMS_DOTNET_LOG")]
    public partial class EMS_DOTNET_LOG
    {
        [Key]
        [Index]
        [Required]
        public DateTime LOGENTRY { get; set; }

        [Required]
        [StringLength(100)]
        public string LOGGER { get; set; }

        [Required]
        [StringLength(50)]
        public string LOGLEVEL { get; set; }

        [StringLength(3000)]
        public string MESSAGE { get; set; }

        [StringLength(3000)]
        public string EXCEPTION { get; set; }

        [StringLength(3000)]
        public string STACKTRACE { get; set; }

        [Required]
        [StringLength(100)]
        public string HOSTNAME { get; set; }

        public override string ToString()
        {
            var result = $"[{HOSTNAME}] {LOGENTRY} {LOGLEVEL,-5} {LOGGER} - {MESSAGE}";
            if (!string.IsNullOrEmpty(STACKTRACE))
            {
                result += Environment.NewLine + STACKTRACE;
            }

            if (!string.IsNullOrEmpty(EXCEPTION))
            {
                result += Environment.NewLine + EXCEPTION;
            }

            return result;
        }
    }
}
