using EM.BusinessLogic.Interfaces.Results;
using FluentValidation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.DomainServices
{
    public static class ValidationResultExtensions
    {
        /// <summary>
        /// Creates a new instance of <see cref="ISaveResult"/> based on <see cref="ValidationResult"/> object
        /// preserving errors, warnings and messages.
        /// </summary>
        /// <param name="validationResult"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        [Trace]
        public static ISaveResult ToSaveResult(this ValidationResult validationResult)
        {
            if (validationResult == null) throw new ArgumentNullException(nameof(validationResult));

            var groups = validationResult.Errors
                 .GroupBy(x => x.Severity)
                 .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).ToList());

            var result = new SaveResult();

            if (groups.TryGetValue(Severity.Error, out List<string> errors)) result.Errors = errors;
            if (groups.TryGetValue(Severity.Warning, out List<string> warnings)) result.Warnings = warnings;
            if (groups.TryGetValue(Severity.Info, out List<string> messages)) result.Messages = messages;

            return result;
        }

        private class SaveResult : ISaveResult
        {
            public bool Successful => Errors.Count == 0;
            public IList<string> Errors { get; set; } = new List<string>();
            public IList<string> Messages { get; set; } = new List<string>();
            public IList<string> Warnings { get; set; } = new List<string>();
            public int RecordsChanged { get; set; }
            public List<int> CreatedIds { get; set; } = new List<int>();

            public SaveResult()
            {

            }
        }
    }
}
