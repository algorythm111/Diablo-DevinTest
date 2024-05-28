using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public  class ParticipantAttributeAutoCompleteResult
    {
        public ParticipantAttributeAutoCompleteResult()
        {
            AttributeValues = new List<string>();
        }
        public decimal AttributeId { get; set; }
        public string Name { get; set; }
        public IList<string> AttributeValues { get; set; }
    }
}
