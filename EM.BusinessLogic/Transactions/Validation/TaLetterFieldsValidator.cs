using System;
using System.IO;
using System.Linq;
using FluentValidation;
using FluentValidation.Validators;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class TaLetterFieldsValidator : PropertyValidator
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<TaLetterFieldsValidator>();

        protected override string GetDefaultMessageTemplate()
        {
            return "The '{PropertyName}' template contains invalid merge fields.";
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
                WordDocument wordDocument;
                try
                {
                    wordDocument = new WordDocument(stream, FormatType.Automatic);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "TaLetterFieldsValidator document open error: {Message}", ex.Message);
                    return true;
                }

                try
                {
                    TaLetter.ConvertTagsToMergeFields(wordDocument);
                    wordDocument.MailMerge.ClearFields = false;
                    wordDocument.MailMerge.RemoveEmptyGroup = true;
                    wordDocument.MailMerge.ExecuteGroup(new MailMergeDataTable("Plan", Enumerable.Empty<string>()));
                    wordDocument.MailMerge.ExecuteGroup(new MailMergeDataTable("EsppPlan", Enumerable.Empty<string>()));
                    wordDocument.MailMerge.ClearFields = true;
                    wordDocument.MailMerge.Execute(Enumerable.Empty<string>());
                    return true;
                }
                catch (Exception e)
                {
                    Log.Error(e, "TaLetterFieldsValidator error: {Message}", e.Message);
                }
            }
            return false;
        }
    }

    public static partial class DefaultValidatorExtensions
    {
        public static IRuleBuilderOptions<T, TProperty> TaLetterFields<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder)
        {
            return ruleBuilder.SetValidator(new TaLetterFieldsValidator());
        }
    }
}
