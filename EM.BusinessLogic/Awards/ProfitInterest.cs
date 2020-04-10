using System;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards
{
    public abstract class ProfitInterest : RestrictedAward, IProfitInterest
    {
        public decimal GrantPrice { get; set; }
        public string VestingType { get; set; }

        public override ISaveResult Delete(IAwardRepository repo, int companyId, int userId)
        {
            throw new NotImplementedException();
        }

        public override ISaveResult Save(IAwardRepository repo, IAwardValidationRepository valRepo,
            IPlanRepository planRepo, int userId, int companyId)
        {
            throw new NotImplementedException();
        }
    }
}
