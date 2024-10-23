using System;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using Datadog.Trace.Annotations;

namespace EM.Services.Helpers
{
    /// <summary>
    /// 
    /// </summary>
    public class DateTimeParameterBinding : HttpParameterBinding
    {
        /// <summary>
        /// 
        /// </summary>
        public string DateFormat { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool ReadFromQueryString { get; set; }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="descriptor"></param>
        public DateTimeParameterBinding(HttpParameterDescriptor descriptor)
            : base(descriptor)
        { }

        /// <summary>Asynchronously executes the binding for the given request.</summary>
        /// <returns>A task object representing the asynchronous operation.</returns>
        /// <param name="metadataProvider">Metadata provider to use for validation.</param>
        /// <param name="actionContext">The action context for the binding. The action context contains the parameter dictionary that will get populated with the parameter.</param>
        /// <param name="cancellationToken">Cancellation token for cancelling the binding operation.</param>
        [Trace]
        public override Task ExecuteBindingAsync(
            ModelMetadataProvider metadataProvider,
            HttpActionContext actionContext,
            CancellationToken cancellationToken)
        {
            string dateToParse = null;
            string paramName = this.Descriptor.ParameterName;

                // reading from query string
            var nameVal = actionContext.Request.GetQueryNameValuePairs();
            dateToParse = nameVal.FirstOrDefault(q => q.Key.Equals(paramName)).Value;

            DateTime? dateTime = null;
            if (!string.IsNullOrEmpty(dateToParse))
            {
                DateTime validDate;
                if (DateTime.TryParse(dateToParse, CultureInfo.InvariantCulture, DateTimeStyles.None, out validDate))
                {
                    dateTime = validDate.ToUniversalTime();
                }
            }

            SetValue(actionContext, dateTime);

            return Task.FromResult<object>(null);
        }
    }
}