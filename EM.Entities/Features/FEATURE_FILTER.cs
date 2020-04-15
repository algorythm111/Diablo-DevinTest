using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Features
{
    /// <summary>
    /// The purpose of this table is to provide ids of records that should be removed if the feature is not enabled.
    /// The key is used to indicate which feature we are referencing. The consumer must determine which record types
    /// the ids belong to base on the key.
    /// </summary>
    [Table("FEATURE_FILTER")]
    public class FEATURE_FILTER
    {
        [Key]
        public decimal ID { get; set; }
        [Required]
        [StringLength(255)]
        public string KEY { get; set; }
        public decimal REFERENCEID { get; set; }
    }
}
