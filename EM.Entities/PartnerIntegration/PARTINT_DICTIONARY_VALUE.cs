using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.PartnerIntegration
{
    [Table("PARTINT_DICTIONARY_VALUE")]
    public partial class PARTINT_DICTIONARY_VALUE
    {
        public PARTINT_DICTIONARY_VALUE() { }

        [Key, ForeignKey("PARTINT_DICTIONARY_KEY")]
        public decimal PARTINTDICTIONARYKEYID { get; set; }

        [StringLength(4000)]
        public string VALUE { get; set; }

        public DateTime LASTMODIFIEDDATE { get; set; }

        public virtual PARTINT_DICTIONARY_KEY PARTINT_DICTIONARY_KEY { get; set; }
    }
}
