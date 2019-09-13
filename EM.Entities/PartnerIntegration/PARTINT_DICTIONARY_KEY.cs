using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.PartnerIntegration
{
    [Table("PARTINT_DICTIONARY_KEY")]
    public partial class PARTINT_DICTIONARY_KEY
    {
        public PARTINT_DICTIONARY_KEY() { }

        [Key]
        public decimal PARTINTDICTIONARYKEYID { get; set; }

        public decimal PARTNERID { get; set; }

        [StringLength(32)]
        public string NAME { get; set; }

        [StringLength(255)]
        public string DESCRIPTION { get; set; }

        public DateTime LASTMODIFIEDDATE { get; set; }

        public virtual PARTINT_DICTIONARY_VALUE PARTINT_DICTIONARY_VALUE { get; set; }

        public virtual PARTINT_PARTNER PARTINT_PARTNER { get; set; }
    }
}
