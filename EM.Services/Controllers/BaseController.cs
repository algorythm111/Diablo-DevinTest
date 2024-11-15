using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Results;
using AutoMapper;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.DTO;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Base controller which all controllers should inherit from. Attributes on this base controller will ensure you are authenticated
    /// and also populate your session variable from Oracle. DO NOT MODIFY THIS CLASS.
    /// </summary>
    public abstract class BaseController : ApiController
    {
        private SessionValues _sessionValues = null;
        private const string logiSessionID = "LogiSessionId";

        ///<summary>
        /// Do not put anything action specific in the ctor as it won't be found
        /// Note: [BaseAuthentication] attribute are enforced as global filters in WebApiConfig.cs
        /// </summary>
        protected BaseController()
        {

        }

        /// <summary>
        /// Dynamically load session values for the currently logged in user on demand.
        /// </summary>
        protected SessionValues SessionVars
        {

            get
            {
                if (RequestContext.Principal != null)
                {
                    if (_sessionValues == null)
                    {
                        _sessionValues = Request.LoadSessionValues();
                        if (string.IsNullOrEmpty(_sessionValues.SUID))
                        {
                            _sessionValues = RequestContext.Principal.Identity.IsAuthenticated ? RequestContext.Principal.Identity.CreateSessionValues() : new SessionValues();
                            Request.Properties.Add("SessionVars", _sessionValues);
                        }
                    }
                    SetHttpContextItems(logiSessionID, _sessionValues.LogiSessionId);

                    return _sessionValues;
                }
                return new SessionValues();
            }
        }

        public void SetHttpContextItems(string key,string value)
        {
            if (HttpContext.Current != null)
            {
                if (!HttpContext.Current.Items.Contains(key))
                {
                    HttpContext.Current.Items.Add(key, value);
                }
                else
                {
                    HttpContext.Current.Items[key] = value;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TDto"></typeparam>
        /// <param name="action"></param>
        /// <param name="boId"></param>
        /// <returns></returns>
        [Trace]
        protected HttpResponseMessage GetResponseById<TDto>(Func<int, IFuncClass> action, int boId)
        {
            var bo = action(boId);
            var dto = Mapper.Map<TDto>(bo);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TDto"></typeparam>
        /// <param name="action"></param>
        /// <returns></returns>
        [Trace]
        protected HttpResponseMessage GetResponse<TDto>(Func<IFuncClass> action)
        {
            return Request.CreateResponse(Mapper.Map<TDto>(action()));
        }

        /// <summary>
        /// Get current api address.
        /// </summary>
        /// <returns>Current server url address.</returns>
        protected string GetCurrentUrl()
        {
            var host = Request.RequestUri.DnsSafeHost;
            return Request.RequestUri.Scheme + @"://" + host;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TDto"></typeparam>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="action"></param>
        /// <returns></returns>
        [Trace]
        protected HttpResponseMessage GetListResponseMessage<TDto, TResponse>(Func<List<TResponse>> action) where TDto : List<BaseDto>
        {
            var bo = action();
            var dtos = Mapper.Map<TDto>(bo);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TDto"></typeparam>
        /// <param name="action"></param>
        /// <returns></returns>
        [Trace]
        protected HttpResponseMessage GetResponseMessage<TDto>(Func<IFuncClass> action) where TDto : class
        {
            return Request.CreateResponseMessage(Mapper.Map<TDto>(action()));
        }

        /// <inheritdoc cref="ApiController.Ok"/>
        [Trace]
        protected OkNegotiatedContentResult<MetaData<IEnumerable<T>>> Ok<T>(IEnumerable<T> content,
            int totalRecords = 0, int page = 1, int pageSize = 0)
        {
            var collection = content.ToList();
            pageSize = pageSize == 0
                ? totalRecords == 0 ? collection.Count : totalRecords
                : pageSize;

            totalRecords = totalRecords == 0 ? collection.Count : totalRecords;
            var returnedResults = collection.Count;
            var metadata = new MetaData<IEnumerable<T>>
            {
                Data = collection,
                Page = page,
                PageSize = pageSize,
                ReturnedResults = returnedResults,
                StatusCode = HttpStatusCode.OK,
                Timestamp = DateTime.UtcNow,
                TotalResults = totalRecords
            };

            return base.Ok(metadata);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TBo"></typeparam>
        /// <param name="dto"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        //protected HttpResponseMessage PersistBO<TBo>(Func<TBo, ISaveResult> action, BaseDto dto) where TBo : IValidatable
        [Trace]
        protected HttpResponseMessage PersistBO<TBo>(Func<TBo, ISaveResult> action, BaseDto dto)
        {
            var bo = Mapper.Map<TBo>(dto);
            //var validationResult = bo.Validate();
            //if (!validationResult.IsValid)
            //{
            //    var errors = validationResult.Errors.Select(error => error.ErrorMessage).ToList();
            //    return CreateErrorResponse(errors);
            //}

            var result = action(bo);
            return !result.Successful
                ? CreateErrorResponse(result.Errors.ToList())
                : Request.CreateResponseMessage(result);
        }

        /// <summary>
        /// Create error responce.
        /// </summary>
        /// <param name="validateResult">Validation result.</param>
        /// <returns>HttpResponseMessage</returns>
        [Trace]
        protected HttpResponseMessage CreateErrorResponse(ValidationResult validateResult)
        {
            var errors = validateResult.Errors.Select(x => x.ErrorMessage).ToList();
            return CreateErrorResponse(errors);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="errors"></param>
        /// <returns></returns>
        [Trace]
        protected HttpResponseMessage CreateErrorResponse(IList<string> errors)
        {
            var errResult = new SaveResult();
            errors.ForEach(e => errResult.AddError(e));
            return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
        }

        /// <summary>
        /// Helper method to create response based on if the result was successful or not
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        [Trace]
        protected HttpResponseMessage CreateResponseFromResult(ISaveResult result)
        {
            if (result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            return Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }
    }
}