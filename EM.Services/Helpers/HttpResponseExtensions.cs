using System;
using System.Collections;
using System.Net;
using System.Net.Http;
using System.Text;
using EM.DTO;
using NewRelic.Api.Agent;

namespace EM.Services.Helpers
{
    /// <summary>
    /// Helper methods for HTTP responses
    /// </summary>
    public static class HttpResponseExtensions
    {
        /// <summary>
        /// Creates metadata for your response and wraps your content inside of it
        /// </summary>
        /// <typeparam name="T">Type of your data</typeparam>
        /// <param name="req">API Controller request message</param>
        /// <param name="data">Your data</param>
        /// <param name="responseCode">HttpStatusCode</param>
        /// <param name="totalRecords">How many there could ever be</param>
        /// <param name="page">Supplied page #</param>
        /// <param name="pageSize">Supplied page size</param>
        /// <remarks>
        /// If the HTTP status code is not supplied, it will default to 200 (OK)
        /// If the page # and page size are not supplied, they will be calculated.
        /// </remarks>
        /// <returns></returns>
        [Transaction]
        public static HttpResponseMessage CreateResponseMessage<T>(this HttpRequestMessage req, T data,
            int totalRecords = 0,
            HttpStatusCode responseCode = HttpStatusCode.OK,
            int page = 1, int pageSize = 0) where T : class
        {

            int returnedResults = 1;
            if (data is ICollection)
            {
                var collectionData = (ICollection)data;
                if (pageSize == 0)
                {
                    pageSize = totalRecords == 0 ? collectionData.Count : totalRecords;
                }

                if (totalRecords == 0) totalRecords = collectionData.Count;
                returnedResults = collectionData.Count;
            }



            var metaData = new MetaData<T>
            {
                Data = data,
                Page = page,
                PageSize = pageSize,
                Timestamp = DateTime.Now,
                TotalResults = totalRecords,
                ReturnedResults = returnedResults
            };

            return req.CreateResponse(responseCode, metaData);
        }

        [Transaction]
        public static HttpResponseMessage CreateJsonResponse(this HttpRequestMessage req, string json)
        {
            HttpResponseMessage response = req.CreateResponse();
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }
    }
}
