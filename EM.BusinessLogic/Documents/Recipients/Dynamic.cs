using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using System.Collections.Generic;

namespace EM.BusinessLogic.Documents.Recipients
{
    public class Dynamic : RecipientBase
    {
        public RecipientDynamicType DynamicType { get; set; }
        public IList<ILink> Links { get; set; }
    }
}
