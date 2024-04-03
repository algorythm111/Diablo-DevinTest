using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    [Table("EMS_PARTICIPANT_MASK_ENTITY")]
    public partial class EMS_PARTICIPANT_MASK_ENTITY
    {
        public EMS_PARTICIPANT_MASK_ENTITY()
        {
            // Initialize any collections if needed
        }
        public int MASKID { get; set; }
        public string MASKNAME { get; set; }
        public int COMPANYID { get; set; }
        public string ISDELETED { get; set; }
        public int LASTMODUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }

        // Define any navigation properties if needed
    }

}
