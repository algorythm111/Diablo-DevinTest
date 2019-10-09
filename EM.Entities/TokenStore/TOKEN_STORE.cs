using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.TokenStore
{
    [Table("TOKEN_STORE")]
    public partial class TOKEN_STORE
    {
        public TOKEN_STORE() { }

        [Key]
        public decimal TOKENSTOREID { get; set; }

        public decimal TOKENVALIDITYID { get; set; }

        [Required]
        [StringLength(255)]
        public string TOKENVALUE { get; set; }

        public DateTime CREATED { get; set; }

        public DateTime NOTVALIDBEFORE { get; set; }

        public DateTime EXPIRATION { get; set; }

        public decimal MAXATTEMPTS { get; set; }

        public decimal ATTEMPTS { get; set; }

        public virtual TOKEN_VALIDITY TOKEN_VALIDITY { get; set; }
    }
}
