using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Communications
{
    public class WorkflowItem : BaseEntity
    {
        public string CodeDescription { get; set; }
        public int? ItemCodeTypeId { get; set; }
    }
}