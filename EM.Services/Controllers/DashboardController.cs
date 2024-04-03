using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using EM.Services.Attributes;
using Newtonsoft.Json;
using NewRelic.Api.Agent;
using System.Web.Script.Serialization;
using EM.DTO.Dashboard;

namespace EM.Services.Controllers
{
    [RoutePrefix("api/dashboard")]
    public class DashboardController : BaseController
    {
        [HttpGet]
        [Route("DundasDashboardDetails")]
        public HttpResponseMessage GetDundasDashboardDetails()
        {
            try
            {
                DundasDashboardDTO response = new DundasDashboardDTO
                {
                    DashboardId = GetDundasDashboardId(),
                    SessionId = SessionVars.SUID,
                    LogonToken = GetDundasLogonToken()
                };

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        /// <summary>
        /// Gets Dashboard details by dashboardID
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpGet]
        [Route("DundasDashboardDetails/{dashboardId}")]
        [ResponseType(typeof(string))]
        [SkipURLCheck] 
        [Transaction(Web = true)]
        public HttpResponseMessage GetDundasDashboard(string dashboardId)
        {
            try
            {
                var response = new DundasDashboardDTO
                {
                    DashboardId = dashboardId,
                    SessionId = SessionVars.SUID,
                    LogonToken = GetDundasLogonToken(),
                };

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        private string GetDundasLogonToken()
        {
            var logOnTokenOptions = new
            {
                accountName = Constants.Constants.DundasBIViewerUsername,
                password = Constants.Constants.DundasBIViewerPassword,
            };

            // Create the REST logon endpoint URI.
            UriBuilder uriBuilder = new UriBuilder(Constants.Constants.DundasBIServerUri);
            uriBuilder.Path = uriBuilder.Path.TrimEnd('/') + "/api/LogOn/Token/";
            Uri logonEndpoint = uriBuilder.Uri;

            // Create string used in request body.
            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            string logOnTokenOptionsAsString =
                javaScriptSerializer.Serialize(logOnTokenOptions);

            // Create the HttpWebRequest.
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(logonEndpoint);
            request.Method = "POST";
            request.UseDefaultCredentials = true;
            request.ContentType = "application/json";
            request.ContentLength = logOnTokenOptionsAsString.Length;

            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                streamWriter.Write(logOnTokenOptionsAsString);
            }

            var response = request.GetResponse() as HttpWebResponse;

            if (response.StatusCode == HttpStatusCode.OK)
            {
                using (var streamReader = new StreamReader(response.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();
                    var responseData = JsonConvert.DeserializeObject<Dictionary<string, object>>(result);
                    if (responseData.ContainsKey("logOnToken"))
                    {
                        return responseData["logOnToken"].ToString();
                    }
                }
            }

            throw new InvalidOperationException("Failed to retrieve Dundas logon token.");
        }

        private string GetDundasDashboardId()
        {
            return Constants.Constants.DundasBIDashboard;
        }
    }
}

