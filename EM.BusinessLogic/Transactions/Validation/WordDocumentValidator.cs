using System;
using System.IO;
using FluentValidation;
using FluentValidation.Validators;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class WordDocumentValidator : PropertyValidator
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<WordDocumentValidator>();

        protected override string GetDefaultMessageTemplate()
        {
            return "'{PropertyName}' is not a valid Word Document.";
        }

        protected override bool IsValid(PropertyValidatorContext context)
        {
            byte[] value = context.PropertyValue as byte[];

            // Optional values are always valid.
            if (value == null)
            {
                return true;
            }

            using (var stream = new MemoryStream(value))
            {
                try
                {
                    var wordDocument = new WordDocument(stream, FormatType.Automatic);
                    return !wordDocument.HasMacros; // per OWASP, do not allow macros
                }
                catch (Exception e)
                {
                    Log.Error(e, "WordDocumentValidator error: " + e.Message);
                }
            }
            return false;
        }
    }

    public static partial class DefaultValidatorExtensions
    {
        /// <summary>
        /// Defines a 'word document' validator on the current rule builder.
        /// The validation will succeed if the property value is a valid Word file with no macroses in it, 
        /// and fails otherwise.
        /// </summary>
        /// <typeparam name="T">Type of object being validated</typeparam>
        /// <typeparam name="TProperty">Type of property being validated</typeparam>
        /// <param name="ruleBuilder">The rule builder on which the validator should be defined</param>
        /// <returns></returns>
        public static IRuleBuilderOptions<T, TProperty> WordDocument<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder)
        {
            return ruleBuilder.SetValidator(new WordDocumentValidator());
        }
    }
}
