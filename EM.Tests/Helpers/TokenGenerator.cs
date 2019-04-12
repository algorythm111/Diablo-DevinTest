using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using EM.Entities;
using EM.Utilities.Helpers;
using Microsoft.Owin.Testing;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;

namespace EM.Tests.Helpers
{
    public class TokenGenerator
    {
        private IOracleContext _context;

        public TokenGenerator(IOracleContext context)
        {
            _context = context;
        }


        public Dictionary<string, string> GenerateAll()
        {
            return GenerateAll(ConfigurationManager.AppSettings["username"],
                ConfigurationManager.AppSettings["password"]);
        }

        public Dictionary<string, string> GenerateAll(string userName, string password)
        {
            using (var server = TestServer.Create<TestingConfig>())
            {
                var client = server.HttpClient;
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var requestParams = new List<KeyValuePair<string, string>>();
                requestParams.Add(new KeyValuePair<string, string>("username", userName));
                requestParams.Add(new KeyValuePair<string, string>("password", password));
                requestParams.Add(new KeyValuePair<string, string>("grant_type", "password"));
                var postContent = new FormUrlEncodedContent(requestParams);

                var response = client.PostAsync("token", postContent);
                string result = response.Result.Content.ReadAsStringAsync().Result;
                var values = JsonConvert.DeserializeObject<Dictionary<string, string>>(result);
                return values;
            }

        }

        public Dictionary<string, string> FireRefresh(string refreshToken)
        {
            using (var server = TestServer.Create<TestingConfig>())
            {
                var client = server.HttpClient;
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var requestParams = new List<KeyValuePair<string, string>>();
                requestParams.Add(new KeyValuePair<string, string>("refresh_token", refreshToken));
                requestParams.Add(new KeyValuePair<string, string>("grant_type", "refresh_token"));
                var postContent = new FormUrlEncodedContent(requestParams);

                var response = client.PostAsync("token", postContent);
                string result = response.Result.Content.ReadAsStringAsync().Result;
                var values = JsonConvert.DeserializeObject<Dictionary<string, string>>(result);
                return values;
            }
        }

        public string CreateAuthHeader(string token)
        {
            return "Bearer " + token;
        }
    }


}
