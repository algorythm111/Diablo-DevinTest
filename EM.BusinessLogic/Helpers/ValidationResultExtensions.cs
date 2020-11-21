using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Helpers
{
    public static class ValidationResultExtensions
    {
        [Transaction]
        public static ValidationResult Combine(this ValidationResult firstResult, ValidationResult secondResult)
        {
            var newResult = firstResult;
            foreach (var err in secondResult.Errors)
            {
                newResult.Errors.Add(err);
            }
            return newResult;
        }
    }
}
