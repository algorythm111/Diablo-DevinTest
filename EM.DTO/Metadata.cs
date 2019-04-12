using System;
using System.Net;

namespace EM.DTO
{
    /// <summary>
    /// Generic collection wrapper that includes metadata
    /// </summary>
    /// <typeparam name="T">Underlying datatype of what is being wrapped</typeparam>
    public class MetaData<T> where T : class
    {
        /// <summary>
        /// Which page was originally requested
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// Page size of the original request
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// How many results are available
        /// </summary>
        public int TotalResults { get; set; }

        /// <summary>
        /// How many results you are getting back
        /// </summary>
        public int ReturnedResults { get; set; }

        /// <summary>
        /// Actual data 
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// When the data was generated
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// HTTP Status of the request that generated the metadata.
        /// </summary>
        public HttpStatusCode StatusCode { get; set; }

    }
}