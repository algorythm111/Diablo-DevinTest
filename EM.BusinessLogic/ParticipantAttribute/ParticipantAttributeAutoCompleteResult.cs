using System.Collections.Generic;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeAutoCompleteResult
    {
        public ParticipantAttributeAutoCompleteResult()
        {
            AttributeValues = new List<string>();
        }
        public long AttributeId { get; set; }
        public string Name { get; set; }
        public IList<string> AttributeValues { get; set; }
    }
}
