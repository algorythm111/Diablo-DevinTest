using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Exercises
{
    [Table("EMS_EXERCISE_ACTION_TYPE")]
    public partial class EMS_EXERCISE_ACTION_TYPE
    {
        public EMS_EXERCISE_ACTION_TYPE()
        {
            EMS_EXERCISE_ACTION = new HashSet<EMS_EXERCISE_ACTION>();
        }

        [Key]
        public decimal ACTIONTYPEID { get; set; }

        [Required]
        [StringLength(40)]
        public string ACTIONCODE { get; set; }

        [Required]
        [StringLength(200)]
        public string ACTIONDESCR { get; set; }

        public virtual ICollection<EMS_EXERCISE_ACTION> EMS_EXERCISE_ACTION { get; set; }
    }
}
