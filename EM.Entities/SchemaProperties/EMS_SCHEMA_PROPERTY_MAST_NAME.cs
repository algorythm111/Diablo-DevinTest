using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.SchemaProperties
{ 
    [Table("EMS_SCHEMA_PROPERTY_MAST_NAME")]
    public partial class EMS_SCHEMA_PROPERTY_MAST_NAME
    {
        public EMS_SCHEMA_PROPERTY_MAST_NAME()
        {
            EMS_SCHEMA_PROPERTY_MAST_VALUE = new HashSet<EMS_SCHEMA_PROPERTY_MAST_VALUE>();
        }

        [Key]
        public decimal SCHEMAPROPERTYNAMEID { get; set; }

        [Required]
        [StringLength(50)]
        public string NAME { get; set; }

        [StringLength(1024)]
        public string DEFAULTVALUE { get; set; }

        [StringLength(200)]
        public string DESCRIPTION { get; set; }

        public DateTime LASTMODIFIEDDATETIME { get; set; }

        public virtual ICollection<EMS_SCHEMA_PROPERTY_MAST_VALUE> EMS_SCHEMA_PROPERTY_MAST_VALUE { get; set; }
    }
}
