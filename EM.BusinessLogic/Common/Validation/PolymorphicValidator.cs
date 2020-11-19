using FluentValidation;
using FluentValidation.Results;
using FluentValidation.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Common.Validation
{
    //Taken from GitHub FluentValidation issue #111: https://github.com/FluentValidation/FluentValidation/issues/111
    public class PolymorphicValidator<TBaseClass> : NoopPropertyValidator
    {
        Dictionary<Type, IValidator> derivedValidators = new Dictionary<Type, IValidator>();

        [Transaction]
        public PolymorphicValidator<TBaseClass> Add<TDerived>(IValidator<TDerived> derivedValidator) where TDerived : TBaseClass
        {
            derivedValidators[typeof(TDerived)] = derivedValidator;
            return this;
        }

        [Transaction]
        public override IEnumerable<ValidationFailure> Validate(PropertyValidatorContext context)
        {
            // bail out if the property is null 
            if (context.PropertyValue == null) return Enumerable.Empty<ValidationFailure>();

            // Make sure property is of correct type
            IEnumerable<TBaseClass> collection = context.PropertyValue as IEnumerable<TBaseClass>;
            if (collection == null) return Enumerable.Empty<ValidationFailure>();

            var results = new List<ValidationFailure>();

            int index = 0;
            foreach (TBaseClass item in collection)
            {
                IValidator derivedValidator;

                // Find the validator to use based on actual type of the element.
                var actualType = item.GetType();
                if (derivedValidators.TryGetValue(actualType, out derivedValidator))
                {
                    var newContext = context.ParentContext.CloneForChildValidator(instanceToValidate: item);
                    newContext.PropertyChain.Add(context.Rule.PropertyName);
                    newContext.PropertyChain.AddIndexer(index);

                    // Execute child validator. 
                    results.AddRange(derivedValidator.Validate(newContext).Errors);
                }

                index++;
            }

            return results;
        }
    }
}
