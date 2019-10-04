using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.TokenStore
{
    [Table("TOKEN_VALIDITY")]
    public partial class TOKEN_VALIDITY
    {
        public TOKEN_VALIDITY()
        {
            TOKEN_STORE = new HashSet<TOKEN_STORE>();
        }

        [Key]
        public decimal TOKENVALIDITYID { get; set; }

        [Required]
        [StringLength(32)]
        public string TOKENVALIDITYCODE { get; set; }

        [Required]
        [StringLength(255)]
        public string DESCRIPTION { get; set; }

        public DateTime CREATED { get; set; }

        public virtual ICollection<TOKEN_STORE> TOKEN_STORE { get; set; }
    }
}
