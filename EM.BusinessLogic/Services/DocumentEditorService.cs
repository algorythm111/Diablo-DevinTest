using System;
using System.IO;
using System.Web;
using Syncfusion.EJ2.DocumentEditor;
using Syncfusion.EJ2.SpellChecker;

namespace EM.BusinessLogic.Services
{
    public class DocumentEditorService
    {
        public string Import(HttpPostedFile file)
        {
            Stream stream = file.InputStream;
            stream.Position = 0;
            var document = WordDocument.Load(stream, GetFormatType(file));
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(document);
            document.Dispose();
            return json;
        }

        public string SystemClipboard(string inputString, string type)
        {
            try
            {
                var document = WordDocument.LoadString(inputString, GetFormatTypeByFileExtension(type));
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(document);
                document.Dispose();
                return json;
            }
            catch
            {
                return "";
            }
        }

        public string[] ComputeHash(string passwordBase64, string saltBase64, int spinCount)
        {
            return WordDocument.ComputeHash(passwordBase64, saltBase64, spinCount);
        }

        public SpellChecker GetSuggestions(int languageID, string data, bool checkSpelling, bool checkSuggestion)
        {
            SpellChecker spellCheck = new SpellChecker();
            try
            {
                spellCheck.GetSuggestions(languageID, data, checkSpelling, checkSuggestion, addWord: false);
            }
            catch { }

            return spellCheck;
        }

        public SpellChecker CheckSpelling(int languageID, string textToCheck)
        {
            SpellChecker spellCheck = new SpellChecker();
            try
            {
                spellCheck.CheckSpelling(languageID, textToCheck);
            }
            catch { }
            return spellCheck;
        }

        private static FormatType GetFormatType(HttpPostedFile file)
        {
            try
            {
                return GetFormatTypeByContentType(file.ContentType);
            }
            catch (NotSupportedException)
            {
                var ext = Path.GetExtension(file.FileName);
                return GetFormatTypeByFileExtension(ext);
            }
        }

        private static FormatType GetFormatTypeByFileExtension(string ext)
        {
            switch (ext?.ToLower())
            {
                case ".dotx":
                case ".docx":
                case ".docm":
                case ".dotm":
                    return FormatType.Docx;
                case ".dot":
                case ".doc":
                    return FormatType.Doc;
                case ".rtf":
                    return FormatType.Rtf;
                case ".txt":
                    return FormatType.Txt;
                case ".xml":
                    return FormatType.WordML;
                case ".html":
                    return FormatType.Html;
                default:
                    throw new NotSupportedException("EJ2 DocumentEditor does not support this file format.");
            }
        }

        private static FormatType GetFormatTypeByContentType(string contentType)
        {
            switch (contentType?.ToLower())
            {
                case "application/vnd.openxmlformats-officedocument.wordprocessingml.template":
                case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                case "application/vnd.ms-word.document.macroEnabled.12":
                case "application/vnd.ms-word.template.macroEnabled.12":
                    return FormatType.Docx;

                case "application/msword":
                    return FormatType.Doc;

                case "application/rtf":
                    return FormatType.Rtf;

                case "text/plain":
                case "text/*":
                    return FormatType.Txt;

                case "text/xml":
                case "application/xml":
                    return FormatType.WordML;

                case "text/html":
                    return FormatType.Html;

                default:
                    throw new NotSupportedException("EJ2 DocumentEditor does not support this file format.");
            }
        }
    }
}
