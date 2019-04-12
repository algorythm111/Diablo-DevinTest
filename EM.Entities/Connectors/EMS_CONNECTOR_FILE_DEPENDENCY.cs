using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_FILE_DEPENDENCY")]
    public partial class EMS_CONNECTOR_FILE_DEPENDENCY
    {
        [Key]
        public decimal CONNECTORFILEDEPENDENCYID { get; set; }

        public decimal PARENTFILEID { get; set; }

        public decimal DEPENDENTFILEID { get; set; }

        public virtual EMS_CONNECTOR_FILE EMS_CONNECTOR_FILE { get; set; }

        public virtual EMS_CONNECTOR_FILE EMS_CONNECTOR_FILE1 { get; set; }
    }
}
