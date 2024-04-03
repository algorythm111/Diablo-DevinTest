using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_MASK_USER_MAPPING")]
    public partial class EMS_PARTICIPANT_MASK_USER_MAPPING
    {
        public EMS_PARTICIPANT_MASK_USER_MAPPING()
        {
            // Initialize any collections if needed
        }
        public int ID { get; set; }
        public int MASKID { get; set; }
        public int USERID { get; set; }
        public int? USERROLEID { get; set; }
        public int LASTMODUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }

        // Define any navigation properties if needed
    }
}
