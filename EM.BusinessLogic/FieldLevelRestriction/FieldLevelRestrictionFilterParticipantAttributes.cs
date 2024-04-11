using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilterParticipantAttributes
    {


        public decimal ID { get; set; }
        public decimal PARTICIPANTATTRIBUTEID { get; set; }
        public decimal FILTERID { get; set; }
        public string PARTICIPANYATTRIBUTEVALUE { get; set; }
        public System.DateTime CREATIONDATE { get; set; }
        public decimal CREATEDBYUSERID { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public System.DateTime LASTMODDATETIME { get; set; }


    }
}
