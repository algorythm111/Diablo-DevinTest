using FluentValidation.Results;

namespace EM.BusinessLogic.Helpers
{
    public static class ValidationResultExtensions
    {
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
