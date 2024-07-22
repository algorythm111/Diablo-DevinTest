using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;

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
        public ISaveResult<Guid> GetErrorResultGeneric(ValidationResult sourceValidationErrors)
        {
            var errorResult = new ErrorResultGeneric<Guid>();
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

        [Transaction]
        public static ISaveResult GetErrorResult(params string[] errors)
        {
            if (errors == null) throw new ArgumentNullException(nameof(errors));
            
            var errorResult = new ErrorResult();
            foreach (var err in errors)
            {
                errorResult.Errors.Add(err);
            }
            return errorResult;
        }
    }
}
