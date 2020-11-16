using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO;
using EM.DTO.Communications;
using EM.Entities.Results;
using EM.Services.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.Enums;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("documents")]
    public class DocumentController : BaseController
    {
        private static readonly log4net.ILog log =
            log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IDocumentRepository _documentRepository;

        /// <summary>
        /// ctor for DI
        /// </summary>
        /// <param name="documentRepository"></param>
        public DocumentController(IDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(MetaData<List<DocumentDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetAllDocuments()
        {
            var type = (SessionVars.RoleID == (int)RoleEnum.ESPP_Plan_Admin
                        || SessionVars.RoleID == (int)RoleEnum.ESPP_ACCOUNTING_ADMIN) ? "ESPP" : "LTIP";
            var docs = _documentRepository.GetDocumentList(SessionVars.CompanyID, type);
            var dto = Mapper.Map<List<DocumentDTO>>(docs);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("search")]
        [ResponseType(typeof(MetaData<List<DocumentDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage SearchDocuments(string link, string description, string name)
        {
            var type = (SessionVars.RoleID == (int)RoleEnum.ESPP_Plan_Admin 
                        || SessionVars.RoleID == (int)RoleEnum.ESPP_ACCOUNTING_ADMIN) ? "ESPP" : "LTIP";
            var docs = _documentRepository.GetDocumentList(SessionVars.CompanyID, type, link, description, name);
            var dto = Mapper.Map<DocumentDTO>(docs);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="documentId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{documentId:int}")]
        [ResponseType(typeof(DocumentDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetDocumentDetails(int documentId)
        {
            var bo = _documentRepository.GetDocumentById(SessionVars.CompanyID, documentId);
            var dto = Mapper.Map<DocumentDTO>(bo);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="documentId"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("{documentId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateDocument(int documentId, DocumentDTO dto)
        {
            
            var result = new SaveResult();
            var doc = new Document();
            if (documentId != dto.Id)
            {
                result.Errors.Add("Id mismatch");
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            try
            {
                doc = Mapper.Map<Document>(dto);
            }
            catch (Exception ex)
            {
                log.Error("Error while mapping dto to bo ", ex);
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            var response = doc.Save(_documentRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
            return Request.CreateResponse(response);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="documentId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("{documentId:int}/upload")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateDocument(int documentId)
        {
            var result = new SaveResult();
            if (!Request.Content.IsMimeMultipartContent())
            {
                result.Errors.Add("unsupported media");
                return Request.CreateResponse(HttpStatusCode.UnsupportedMediaType);
            }

            var document = JsonConvert.DeserializeObject<Document>(HttpContext.Current.Request.Form["model"]);
            var file = HttpContext.Current.Request.Files.Count > 0 ?
                            HttpContext.Current.Request.Files[0] : null;
            
            byte[] fileArr = null;
            if (file != null)
            {
                if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["ENV"]) && ConfigurationManager.AppSettings["ENV"].ToString().ToUpper() == "BAML")
                {
                    if (!FileScanner.IsValidUploadFileType(file) || !FileScanner.ScanFile(file))
                    {
                        result.Errors.Add("Invalid file upload");
                        //return Request.CreateResponse(HttpStatusCode.UnsupportedMediaType);
                        return CreateErrorResponse(result.Errors);
                    }
                }

                document.FileName = file.FileName;
                document.ContentType = file.ContentType;
                document.FileSize = file.ContentLength;
                using (var binaryReader = new BinaryReader(file.InputStream))
                {
                    fileArr = binaryReader.ReadBytes(file.ContentLength);
                }
            }
            var response = document.Save(_documentRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, fileArr);
            return Request.CreateResponse(response);
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="dto"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("{documentId:int}")]
        //[ResponseType(typeof(ISaveResult))]
        //public HttpResponseMessage UpdateDocument2(DocumentDTO dto)
        //{
        //    throw new NotImplementedException();
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("options")]
        [ResponseType(typeof(MetaData<Dictionary<string, Dictionary<int, string>>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetDocumentOptions()
        {
            var type = (SessionVars.RoleID == (int)RoleEnum.ESPP_Plan_Admin
                        || SessionVars.RoleID == (int)RoleEnum.ESPP_ACCOUNTING_ADMIN) ? "ESPP" : "LTIP";
            var docs = _documentRepository.GetAvailableOptions(SessionVars.CompanyID, type);
            var response = Request.CreateResponseMessage(docs);
            return response;
        }
              
        /// <summary>
        /// 
        /// </summary>
        /// <param name="documentId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{documentId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteDocument(int documentId)
        {
            var result = _documentRepository.DeleteDocument(SessionVars.CompanyID, documentId);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("{documentId:int}/file")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetDocument(int documentId)
        {
            var document = _documentRepository.GetDocumentById(SessionVars.CompanyID, documentId);

            if(document.DocumentData == null)
                return new HttpResponseMessage(HttpStatusCode.NoContent);

            var response = new HttpResponseMessage(HttpStatusCode.OK);

            var fileName = !string.IsNullOrEmpty(document.FileName) ? document.FileName.Replace(" ", "_") : "";
            var contentType = !string.IsNullOrEmpty(document.ContentType) ? document.ContentType : "application/octet-stream";

            if (!string.IsNullOrEmpty(fileName))
                contentType = $"{contentType}";

            response.Content = new ByteArrayContent(document.DocumentData);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
            response.Content.Headers.ContentDisposition.FileName = fileName;

            return response;
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="documentId"></param>
        ///// <param name="linkTypeId"></param>
        ///// <param name="linkId"></param>
        ///// <returns></returns>
        //[HttpPut]
        //[Route("{documentId}/{linkTypeId}/{linkId}")]
        //[ResponseType(typeof(ISaveResult))]
        //public HttpResponseMessage AddLink(int documentId, int linkTypeId, int linkId)
        //{
        //    var result = _documentRepository.AddLink(SessionVars.CompanyID, documentId, linkTypeId, linkId, true);
        //    var response = Request.CreateResponse(result);
        //    return response;
        //}
    }
}
