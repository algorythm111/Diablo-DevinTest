using System.Net.Http;
using System.Web;
using System.Web.Http;
using EM.BusinessLogic.Services;
using EM.DTO.DocumentEditor;
using EM.Services.Attributes;
using EM.Services.Helpers;

namespace EM.Services.Controllers
{
    /// <summary>
    /// DocumentEditor depends on server side interaction.
    /// https://ej2.syncfusion.com/documentation/document-editor/web-services/mvc
    /// </summary>
    [RoutePrefix("documenteditor")]
    [SkipReadOnlyCheck]
    [SkipURLCheck]
    public class DocumentEditorController : BaseController
    {
        private readonly DocumentEditorService _documentEditorService;

        /// <summary>
        /// Creates a new instance of <see cref="DocumentEditorController"/>.
        /// </summary>
        /// <param name="documentEditorService"></param>
        public DocumentEditorController(DocumentEditorService documentEditorService)
        {
            _documentEditorService = documentEditorService;
        }

        /// <summary>
        /// Import Word Document.
        /// As the Document editor client-side script requires the document in SFDT file format, 
        /// this method converts the Word documents (.dotx,.docx,.docm,.dot,.doc), rich text format documents (.rtf),
        /// and text documents (.txt) into SFDT format.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Import")]
        public HttpResponseMessage Import()
        {
            if (HttpContext.Current.Request.Files.Count == 0) return null;

            HttpPostedFile file = HttpContext.Current.Request.Files[0];
            string json = _documentEditorService.Import(file);
            return Request.CreateJsonResponse(json);
        }

        /// <summary>
        /// Paste with formatting.
        /// This Web API converts the system clipboard data (HTML/RTF) to SFDT format which is required to paste
        /// content with formatting.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SystemClipboard")]
        public HttpResponseMessage SystemClipboard([FromBody] CustomParameterDTO dto)
        {
            if (string.IsNullOrEmpty(dto.Content)) Request.CreateResponse(string.Empty);
            var json = _documentEditorService.SystemClipboard(dto.Content, dto.Type);
            return Request.CreateJsonResponse(json);
        }

        /// <summary>
        /// Restrict editing.
        /// This Web API generates hash from the specified password and salt value which is required for restrict 
        /// editing functionality of Document Editor component.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("RestrictEditing")]
        public HttpResponseMessage RestrictEditing([FromBody] CustomRestrictParameterDTO dto)
        {
            if (string.IsNullOrEmpty(dto.PasswordBase64)) return null;
            var result = _documentEditorService.ComputeHash(dto.PasswordBase64, dto.SaltBase64, dto.SpinCount);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Spell Check by word.
        /// </summary>
        /// https://github.com/SyncfusionExamples/EJ2-Document-Editor-Web-Services/tree/master/ASP.NET%20MVC#steps-to-configure-spell-checker
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SpellCheck")]
        [AllowAnonymous]
        public HttpResponseMessage SpellCheck([FromBody] SpellCheckJsonDataDTO dto)
        {
            var sc = _documentEditorService.GetSuggestions(
                dto.LanguageID, dto.TexttoCheck, dto.CheckSpelling, dto.CheckSuggestion);
            return Request.CreateResponse(sc);
        }

        /// <summary>
        /// Optimized spell check by page.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SpellCheckByPage")]
        [AllowAnonymous]
        public HttpResponseMessage SpellCheckByPage([FromBody] SpellCheckJsonDataDTO dto)
        {
            var sc = _documentEditorService.CheckSpelling(dto.LanguageID, dto.TexttoCheck);
            return Request.CreateResponse(sc);
        }
    }
}