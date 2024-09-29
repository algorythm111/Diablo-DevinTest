using EM.Entities.Companies;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("EMS_GLOBAL_CACHE")]
    public partial class EMS_GLOBAL_CACHE
    {
        [Key]
        public long ID { get; set; }

        public decimal? COMPANYID { get; set; }

        [Required]
        public string CACHEKEY{ get; set; }

        [Required]
        [MaxLength(2000)]
        public string CACHEVALUE { get; set; }

        [Required]
        public DateTime CACHEEXPIRY { get; set; }

        [ForeignKey("COMPANYID")]
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

    }
}
