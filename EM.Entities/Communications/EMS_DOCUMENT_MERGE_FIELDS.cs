using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Communications
{
    [Table("EMS_DOCUMENT_MERGE_FIELDS")]
    public partial class EMS_DOCUMENT_MERGE_FIELDS
    {
        [Key]
        public int DOCUMENTMERGEFIELDSID { get; set; }

        public int DOCUMENTMERGEID { get; set; }

        public string MERGEFIELDDISPLAYNAME { get; set; }

        public string MERGEFIELDSQLNAME { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public int LASTMODUSERID { get; set; }
    }
}
