using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Equityholders
{
    [Table("EMS_EQUITYHOLDER_GROUP_MEMBER")]
    public class EMS_EQUITYHOLDER_GROUP_MEMBER
    {
        [Key]
        public decimal ID { get; set; }
        public decimal EQUITYHOLDERGROUPID { get; set; }
        public decimal EQUITYHOLDERID { get; set; }

        public virtual EMS_EQUITYHOLDER_GROUP EMS_EQUITYHOLDER_GROUP { get; set; }
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}