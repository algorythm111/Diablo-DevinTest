using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using EM.BusinessLogic.Interfaces;
using Newtonsoft.Json;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace EM.BusinessLogic.Transactions
{
    public class TaLetter : BaseEntity
    {
        private static readonly Regex mergeTagRegex = new Regex("\\[\\[([a-zA-Z0-9:]+)\\]\\]"); // e.g. [[Date]]
        private static readonly string[] caseSensitiveTagStarts = new[]
        {
            "Image:",
            "TableStart:Plan",
            "TableEnd:Plan",
            "BeginGroup:Plan",
            "EndGroup:Plan",
            "TableStart:EsppPlan",
            "TableEnd:EsppPlan",
            "BeginGroup:EsppPlan",
            "EndGroup:EsppPlan",
        };

        public string LetterName { get; set; }
        public string Schedule { get; set; }
        public long ControlNumber { get; set; }
        public string ControlNumberPrefix { get; set; }
        public string FileName { get; set; }
        public long ContentLength { get; set; }
        public string ContentType { get; set; }
        public byte[] Bytes { get; set; }

        public TaLetter() { }

        private TaLetter(TaLetter taLetter)
        {
            LetterName = taLetter.LetterName;
            Bytes = taLetter.Bytes;
            FileName = taLetter.FileName;
            ContentType = taLetter.ContentType;
            ContentLength = taLetter.ContentLength;
            Id = taLetter.Id;
            Schedule = taLetter.Schedule;
            ControlNumber = taLetter.ControlNumber;
            ControlNumberPrefix = taLetter.ControlNumberPrefix;
        }

        /// <summary>
        /// Creates a new instance of <see cref="TaLetter"/> converting the document to SFDT format.
        /// </summary>
        /// <returns></returns>
        public TaLetter ToSyncfusionDocument()
        {
            using (Stream stream = new MemoryStream(Bytes))
            {
                var document = Syncfusion.EJ2.DocumentEditor.WordDocument.Load(stream, Syncfusion.EJ2.DocumentEditor.FormatType.Docx);
                string sfdtJson = JsonConvert.SerializeObject(document);
                byte[] bytes = Encoding.UTF8.GetBytes(sfdtJson);

                return new TaLetter(this)
                {
                    Bytes = bytes,
                    FileName = Path.ChangeExtension(FileName, ".sfdt"),
                    ContentType = "application/json",
                    ContentLength = bytes.LongLength,
                };
            }
        }

        /// <summary>
        /// Convert Certent-style merge tags to mail merge fields.
        /// </summary>
        /// <remarks>
        /// For example, <c>[[Date]]</c> will be converted to <c>{ MERGEFIELD Date \@ MM/dd/yyyy \* MERGEFORMAT }</c>
        /// </remarks>
        /// <returns></returns>
        public static void ConvertTagsToMergeFields(WordDocument document)
        {
            if (document == null) throw new ArgumentNullException(nameof(document));

            var textSelections = document.FindAll(mergeTagRegex);
            if (textSelections == null) return;

            foreach (var textSelection in textSelections)
            {
                var textRange = textSelection.GetAsOneRange();
                if (textRange == null) continue; // happens when it is already replaced

                string field = textRange.Text.TrimStart('[').TrimEnd(']');

                int index = Array.FindIndex(caseSensitiveTagStarts, x => field.StartsWith(x, StringComparison.OrdinalIgnoreCase));
                if (index > -1)
                {
                    field = caseSensitiveTagStarts[index] + field.Substring(caseSensitiveTagStarts[index].Length);
                }

                string fieldName = GetFieldName(field);
                var paragraph = new WParagraph(document);
                paragraph.AppendField(fieldName, FieldType.FieldMergeField);
                ApplyParagraphFormat(paragraph.ParagraphFormat, textRange.OwnerParagraph.ParagraphFormat);

                var bodyPart = new TextBodyPart(document);
                bodyPart.BodyItems.Add(paragraph);

                // TODO find out how to properly replace the current textRange only, not all of them in the whole document
                document.ReplaceFirst = true;
                document.Replace(textSelection.SelectedText, bodyPart, false, false);
                document.ReplaceFirst = false;
            }
        }

        /// <summary>
        /// "ControlNumber" --> { MERGEFIELD ControlNumber \* MERGEFORMAT }
        /// "DATE" --> { MERGEFIELD DATE \@ MM/dd/yyyy \* MERGEFORMAT }
        /// "SharesExercised" --> { MERGEFIELD SharesExercised \# #,0 \* MERGEFORMAT }
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        private static string GetFieldName(string fieldName)
        {
            var fieldOptions = "";

            if (fieldName.IndexOf("Date", StringComparison.OrdinalIgnoreCase) > -1)
            {
                fieldOptions = " \\@ MM/dd/yyyy";
            }
            else if (fieldName.IndexOf("Shares", StringComparison.OrdinalIgnoreCase) > -1)
            {
                fieldOptions = " \\# #,0";
            }

            return fieldName + fieldOptions + "  \\* MERGEFORMAT ";
        }

        private static void ApplyParagraphFormat(WParagraphFormat target, WParagraphFormat source)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (source == null) throw new ArgumentNullException(nameof(source));

            // Copy all properties from source to target format using reflection
            foreach (var propertyInfo in source.GetType().GetProperties())
            {
                if (propertyInfo.CanWrite)
                {
                    propertyInfo.SetValue(target, propertyInfo.GetValue(source));
                }
            }
        }
    }
}
