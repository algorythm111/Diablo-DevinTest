using System.ComponentModel.DataAnnotations;

namespace EM.Entities.Equityholders
{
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