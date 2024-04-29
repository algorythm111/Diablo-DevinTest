using System;


namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilterParticipantAttributes
    {


        public decimal Id { get; set; }
        public decimal ParticipantAttributeId { get; set; }
        public bool IsSelected { get; set; }
        public string ParticipantAttributeValue { get; set; }


    }
}
