using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.DeveloperOperations
{
    [Table("APPLICATION_LOG")]
    public partial class APPLICATION_LOG
    {
        public long ID { get; set; }

        public DateTime TIMESTAMP { get; set; }

        public string HOST { get; set; }

        public string APPLICATIONNAME { get; set; }

        public string LOGLEVEL { get; set; }

        public string MESSAGE { get; set; }

        public string EXCEPTION { get; set; }

        [InverseProperty(nameof(APPLICATION_LOG_PROPERTIES.APPLICATION_LOG))]
        public virtual ICollection<APPLICATION_LOG_PROPERTIES> Properties { get; set; } = new HashSet<APPLICATION_LOG_PROPERTIES>();
    }
}
