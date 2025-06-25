using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_LOGIDATACUBE_MASK_FOLDER_DATA")]
    public partial class EMS_LOGIDATACUBE_MASK_FOLDER_DATA
    {
        [Key]
        public long Id { get; set; }
        public long MaskId { get; set; }
        public Guid DatacubeFolderId { get; set; }
        public string RestrictionValue { get; set; }
        public long LastModUserId { get; set; }
        public DateTime LastModDatetime { get; set; }
    }
}
