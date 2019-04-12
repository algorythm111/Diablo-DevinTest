using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Exercises
{
    [Table("EMS_EXERCISE_COST_TYPE")]
    public partial class EMS_EXERCISE_COST_TYPE
    {
        public EMS_EXERCISE_COST_TYPE()
        {
            EMS_EXERCISE_COST = new HashSet<EMS_EXERCISE_COST>();
        }

        [Key]
        public decimal EXERCISECOSTID { get; set; }

        [Required]
        [StringLength(20)]
        public string EXERCISECOSTCODE { get; set; }

        [Required]
        [StringLength(255)]
        public string EXERCISECOSTDESCR { get; set; }

        [StringLength(1)]
        public string PARTONLYFLAG { get; set; }

        [StringLength(1)]
        public string BRKONLYFLAG { get; set; }

        [StringLength(1)]
        public string CUSTOMFEEFLAG { get; set; }

        public virtual ICollection<EMS_EXERCISE_COST> EMS_EXERCISE_COST { get; set; }
    }
}
