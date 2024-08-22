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
                    return true;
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
        public static IRuleBuilderOptions<T, TProperty> WordDocument<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder)
        {
            return ruleBuilder.SetValidator(new WordDocumentValidator());
        }
    }
}
