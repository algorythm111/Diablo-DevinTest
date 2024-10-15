using EM.BusinessLogic.Communications;
using Newtonsoft.Json;
using RestSharp;
using System;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.DomainServices
{
    public static class BoxIntegration
    {
        [Trace]
        public static BoxFileUploadResponse ExecuteRequest(string serviceEndPointUrl, string apikey, byte[] fileData)
        {
            var client = new RestClient();
            client.BaseUrl = new Uri(serviceEndPointUrl);

            var request = new RestRequest(Method.POST);
            request.Resource = "/1/documents";
            request.AddHeader("Authorization", "Token " + apikey);
            request.AddHeader("Content-type", "multipart/form-data");
            request.AddFile("file", fileData, "Restricted Doc");

            var httpResponse = client.Execute(request);

            var response = JsonConvert.DeserializeObject<BoxFileUploadResponse>(httpResponse.Content);

            return response;
        }
    }
}
