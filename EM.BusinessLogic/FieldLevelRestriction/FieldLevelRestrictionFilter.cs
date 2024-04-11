using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using System;
using System.Collections.Generic;
using NewRelic.Api.Agent;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilter : BaseEntity
    {

        public string FilterName { get; set; }
        public decimal CompanyId { get; set; }
        public string IsDeleted { get; set; }
        //public string UserId { get; set; }
        //public string UserRoleId { get; set; }
        public DateTime CreationDate { get; set; }
        public decimal CreatedUserId { get; set; }
        public decimal LastModUserId { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public List<FieldLevelRestrictionFilterParticipantAttributes> lstpartcipantattributeval { get; set; }
        public List<FieldLevelRestrictionFilterFiledValues> lstfiledvalues { get; set; }


        //[Transaction]
        //public ISaveResult Save(int companyId, IFieldLevelRestrictionFilterRepository repo)
        //{
        //    //var validationResult = Validate( int companyId);
        //    //IsValid = validationResult.IsValid;
        //    //if (IsValid)
        //    //{
        //    return repo.Save(companyId, this);
        //}
        //var errFac = new ResultErrorFactory();
        //return errFac.GetErrorResult(validationResult);
    }
}