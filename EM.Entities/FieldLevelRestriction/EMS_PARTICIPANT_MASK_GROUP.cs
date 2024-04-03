using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_MASK_GROUP")]
    public partial class EMS_PARTICIPANT_MASK_GROUP
    {
        public EMS_PARTICIPANT_MASK_GROUP()
        {
            // Initialize any collections if needed
        }
        public int GROUPID { get; set; }
        public string NAME { get; set; }
        public int GROUPLEVEL { get; set; }
        public int? PARENTGROUPID { get; set; }
        public string SHOWINDIVIDUALFIELDS { get; set; }
        public int LASTMODUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }

        // Define any navigation properties if needed
    }
}
