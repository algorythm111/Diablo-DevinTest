using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using EM.BusinessLogic.Interfaces;
using Newtonsoft.Json;
using Syncfusion.DocIO.DLS;
using Syncfusion.EJ2.DocumentEditor;

namespace EM.BusinessLogic.Transactions
{
    public class TaLetter : BaseEntity
    {
        private static readonly Regex mergeTagRegex = new Regex("\\[\\[([a-zA-Z0-9:]+)\\]\\]"); // e.g. [[Date]]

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
                var document = Syncfusion.EJ2.DocumentEditor.WordDocument.Load(stream, FormatType.Docx);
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
        /// [[Date]] --> { MERGEFIELD Date \@ MM/dd/yyyy \* MERGEFORMAT }
        /// </summary>
        /// <returns></returns>
        public TaLetter ConvertTagsToMergeFields()
        {
            using (Stream stream = new MemoryStream(Bytes))
            {
                var document = new Syncfusion.DocIO.DLS.WordDocument(stream, Syncfusion.DocIO.FormatType.Automatic);

                var textSelections = document.FindAll(mergeTagRegex);

                if (textSelections != null)
                {
                    foreach (var textSelection in textSelections)
                    {
                        var textRange = textSelection.GetAsOneRange();

                        if (textRange == null) continue; // happens when it is already replaced

                        var fieldName = textRange.Text.TrimStart('[').TrimEnd(']');
                        var fieldOptions = "";

                        if (fieldName.Contains("Date"))
                        {
                            fieldOptions = " \\@ MM/dd/yyyy";
                        }
                        else if (fieldName.Contains("Shares"))
                        {
                            fieldOptions = " \\# #,##0"; // TODO creates trailing spaces, find out how to fix
                        }

                        var text = fieldName + fieldOptions + "  \\* MERGEFORMAT ";

                        var paragraph = new WParagraph(document);
                        paragraph.AppendField(text, Syncfusion.DocIO.FieldType.FieldMergeField);

                        var bodyPart = new TextBodyPart(document);
                        bodyPart.BodyItems.Add(paragraph);

                        // TODO find out how to replace current occurrence only, not all of them in the whole document
                        document.Replace(textSelection.SelectedText, bodyPart, false, false);
                    }
                }

                using (var s = new MemoryStream())
                {
                    document.Save(s, Syncfusion.DocIO.FormatType.Docx);
                    var bytes = s.ToArray();

                    return new TaLetter(this)
                    {
                        Bytes = bytes,
                        ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                        ContentLength = bytes.LongLength,
                    };
                }
            }
        }
    }
}
