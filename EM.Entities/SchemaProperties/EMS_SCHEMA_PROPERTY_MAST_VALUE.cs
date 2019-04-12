using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.SchemaProperties
{

    [Table("EMS_SCHEMA_PROPERTY_MAST_VALUE")]
    public partial class EMS_SCHEMA_PROPERTY_MAST_VALUE
    {
        [Key]
        public decimal SCHEMAPROPERTYVALUEID { get; set; }

        public decimal SCHEMAPROPERTYNAMEID { get; set; }

        [StringLength(1024)]
        public string VALUE { get; set; }

        [StringLength(50)]
        public string SCHEMANAME { get; set; }

        public DateTime LASTMODIFIEDDATETIME { get; set; }

        public virtual EMS_SCHEMA_PROPERTY_MAST_NAME EMS_SCHEMA_PROPERTY_MAST_NAME { get; set; }
    }
}
