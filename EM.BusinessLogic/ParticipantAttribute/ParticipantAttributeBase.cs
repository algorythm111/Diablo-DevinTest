using System;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string IsTracked { get; set; }
        public string SecurityMatrixEnabled { get; set; }
        public string Disable { get; set; }
        public DateTime LastModDateTime { get; set; }
    }
}
