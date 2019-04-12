using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Communications
{
    public class DocumentCategory : BaseEntity
    {
        public string Category { get; set; }
        public string Prefix { get; set; }
    }
}
