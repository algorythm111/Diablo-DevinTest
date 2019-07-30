using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Importer
{
    [Table("IMP_ERRORLOG_CACHE")]
    public class IMP_ERRORLOG_CACHE
    {
        [Key]
        public int ID { get; set; }
        public int RUNLOGID { get; set; }
        public byte[] ERRORCACHE { get; set; }
        public DateTime CREATEDDATE { get; set; }
    }
}
