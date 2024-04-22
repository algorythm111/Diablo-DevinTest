using System;


namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilterParticipantAttributes
    {


        public decimal ID { get; set; }
        public bool ISSelected { get; set; }
        public decimal PARTICIPANTATTRIBUTEID { get; set; }
        public decimal FILTERID { get; set; }
        public string PARTICIPANYATTRIBUTEVALUE { get; set; }
        public System.DateTime CREATIONDATE { get; set; }
        public decimal CREATEDBYUSERID { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }


    }
}
