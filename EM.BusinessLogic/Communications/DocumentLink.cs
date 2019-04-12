using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Communications
{
    public class DocumentLink : BaseEntity, IFuncClass
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
