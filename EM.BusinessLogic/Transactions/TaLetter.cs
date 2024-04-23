using System.IO;
using System.Text;
using EM.BusinessLogic.Interfaces;
using Newtonsoft.Json;
using Syncfusion.EJ2.DocumentEditor;

namespace EM.BusinessLogic.Transactions
{
    public class TaLetter : BaseEntity
    {
        public string LetterName { get; set; }
        public bool IsEnabled { get; set; }
        public long ControlNumber { get; set; }
        public string ControlNumberPrefix { get; set; }
        public string FileName { get; set; }
        public long ContentLength { get; set; }
        public string ContentType { get; set; }
        public byte[] Bytes { get; set; }

        /// <summary>
        /// Creates a new instance of <see cref="TaLetter"/> converting the document to SFDT format.
        /// </summary>
        /// <returns></returns>
        public TaLetter ToSyncfusionDocument()
        {
            using (Stream stream = new MemoryStream(Bytes))
            {
                WordDocument document = WordDocument.Load(stream, FormatType.Docx);
                string sfdtJson = JsonConvert.SerializeObject(document);
                byte[] bytes = Encoding.UTF8.GetBytes(sfdtJson);

                return new TaLetter()
                {
                    LetterName = LetterName,
                    Bytes = bytes,
                    FileName = Path.ChangeExtension(FileName, ".sfdt"),
                    ContentType = "application/json",
                    ContentLength = bytes.LongLength,
                    Id = Id,
                    IsEnabled = IsEnabled,
                    ControlNumber = ControlNumber,
                    ControlNumberPrefix = ControlNumberPrefix,
                };
            }
        }
    }
}
