using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.DomainServices
{
    public class ResultErrorFactory
    {
        [Transaction]
        public ISaveResult GetErrorResult(ValidationResult sourceValidationErrors)
        {
            var errorResult = new ErrorResult();
            foreach (var err in sourceValidationErrors.Errors)
            {
                errorResult.Errors.Add(err.ErrorMessage);
            }
            return errorResult;
        }

        [Transaction]
        public ISaveResult GetErrorResult(IList<string> errors)
        {
            var errorResult = new ErrorResult();
            foreach (var err in errors)
            {
                errorResult.Errors.Add(err);
            }
            return errorResult;
        }
    }
}
