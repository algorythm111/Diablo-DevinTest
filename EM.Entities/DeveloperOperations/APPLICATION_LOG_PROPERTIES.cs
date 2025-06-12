using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.DeveloperOperations
{
    [Table("APPLICATION_LOG_PROPERTIES")]
    public partial class APPLICATION_LOG_PROPERTIES
    {
        public long ID { get; set; }

        public long APPLICATIONLOGID { get; set; }

        public string NAME { get; set; }
    
        public string VALUE { get; set; }

        [ForeignKey(nameof(APPLICATIONLOGID))]
        public virtual APPLICATION_LOG APPLICATION_LOG { get; set; }
    }
}
