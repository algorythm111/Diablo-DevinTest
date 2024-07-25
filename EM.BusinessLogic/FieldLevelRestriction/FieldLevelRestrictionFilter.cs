using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO.FieldLevelRestriction;
using System;
using System.Collections.Generic;


namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilter1
    {

        public Decimal FilterId { get; set; }
        public string FilterName { get; set; }
        public int CompanyId { get; set; }
        public List<FieldLevelRestrictionFilterParticipantAttributes> LstPartcipantattributeval { get; set; }
        public List<FieldLevelRestrictionFilterFieldValues> LstFieldValues { get; set; }

    }
}