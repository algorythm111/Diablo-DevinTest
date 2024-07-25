using System;


namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilterParticipantAttributes
    {


        public long Id { get; set; }
        public long ParticipantAttributeId { get; set; }
        public bool IsSelected { get; set; }
        public string ParticipantAttributeValue { get; set; }


    }
}
