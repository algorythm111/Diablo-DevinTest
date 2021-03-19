using EM.DTO.Documents.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EM.BusinessLogic.AppMonitoring
{
    public class DocumentManagementAutoDeletePackageRecipientLinkEvent : BaseEvent
    {
        public int CompanyId { get; set; }

        public int EntityId { get; set; }
        
        [JsonConverter(typeof(StringEnumConverter))]
        public RecipientLinkType RecipientLinkType { get; set; }

        public override DiabloEventCategory DiabloEventCategory => DiabloEventCategory.DocumentManagementAutoDeletePackageRecipientLink;
    }
}
