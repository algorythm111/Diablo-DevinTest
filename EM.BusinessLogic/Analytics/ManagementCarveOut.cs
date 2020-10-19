using EM.BusinessLogic.Analytics.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Analytics
{
    public class ManagementCarveOut : BaseEntity
    {
        public CarveOutBasis CarveOutBasis { get; set; }
        public DateTime CreateDate { get; set; }
        public decimal TotalAllocated { get; set; }
        public string CarveOutName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime IssueDate { get; set; }
        public decimal Amount { get; set; }
        public IList<ManagementCarveOutDetail> Details { get; set; } = new List<ManagementCarveOutDetail>();
        public PayoutBasis PayoutBasis { get; set; }
        public int CompanyId { get; set; }

        public ISaveResult Save(IAnalyticsRepository repository, int companyId, int userId)
        {
            if (this.CompanyId == 0)
                this.CompanyId = companyId;

            var validator = new ManagementCarveOutValidator();
            var validation = validator.Validate(this);
            if (validation.IsValid)
            {
                return repository.CreateManagementCarveOut(this, companyId, userId);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validation);
        }
    }
}
