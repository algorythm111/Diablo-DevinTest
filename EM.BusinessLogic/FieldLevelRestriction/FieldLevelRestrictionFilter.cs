using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using System;
using System.Collections.Generic;


namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilter : BaseEntity
    {

        public string FilterName { get; set; }
        public decimal CompanyId { get; set; }
        public string IsDeleted { get; set; }
        public DateTime CreationDate { get; set; }
        public decimal CreatedUserId { get; set; }
        public decimal LastModUserId { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public List<FieldLevelRestrictionFilterParticipantAttributes> LstPartcipantattributeval { get; set; }
        public List<FieldLevelRestrictionFilterFieldValues> LstFieldValues { get; set; }

    }
}