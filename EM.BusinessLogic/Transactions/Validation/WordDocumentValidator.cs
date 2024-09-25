using System;
using System.IO;
using FluentValidation;
using FluentValidation.Validators;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class WordDocumentValidator<T> : PropertyValidator<T, byte[]>
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<WordDocumentValidator<T>>();

        public override string Name => "WordDocumentValidator";

        protected override string GetDefaultMessageTemplate(string errorCode)
        {
            return "'{PropertyName}' is not a valid Word Document.";
        }

        public override bool IsValid(ValidationContext<T> context, byte[] value)
        {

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
        /// <param name="ruleBuilder">The rule builder on which the validator should be defined</param>
        /// <returns></returns>
        public static IRuleBuilderOptions<T, byte[]> WordDocument<T>(this IRuleBuilder<T, byte[]> ruleBuilder)
        {
            return ruleBuilder.SetValidator(new WordDocumentValidator<T>());
        }
    }
}
