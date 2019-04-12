using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Workflow;

namespace EM.Entities.Importer
{

    [Table("IMP_IMPORTERPARAMETERTABLE")]
    public partial class IMP_IMPORTERPARAMETERTABLE
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(25)]
        public string NAME { get; set; }

        [Required]
        [StringLength(80)]
        public string VALUE { get; set; }

        [StringLength(150)]
        public string COMMENTS { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(12)]
        public string SERVICENAME { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(60)]
        public string MACHINENAME { get; set; }

        public virtual EMS_APP_SERVICE_REGISTRY EMS_APP_SERVICE_REGISTRY { get; set; }
    }
}
