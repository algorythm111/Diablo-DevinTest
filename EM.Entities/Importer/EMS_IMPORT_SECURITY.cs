using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Importer
{
    [Table("EMS_IMPORT_SECURITY")]
    public partial class EMS_IMPORT_SECURITY
    {
        [Key, Column(Order = 0)]
        public decimal ROLEID { get; set; }

        [Key, Column(Order = 1)]
        public decimal MASTERINPUTID { get; set; }
    }
}
