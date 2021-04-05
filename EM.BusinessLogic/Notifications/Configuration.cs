using NewRelic.Api.Agent;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EM.BusinessLogic.Notifications
{
    public class Configuration
    {
        public const string KEY_BCC_EMAIL = "BccEmail";
        public const string KEY_DIGIT_TOKEN_TIME_TO_LIVE_MINUTES = "DigitTokenTimeToLiveMinutes";
        public const string KEY_HEADERS = "Headers";
        public const string KEY_HEXADECIMAL_TOKEN_TIME_TO_LIVE_MINUTES = "HexadecimalTokenTimeToLiveMinutes";
        public const string KEY_SENDER_EMAIL = "SenderEmail";
        public const string KEY_SENDER_NAME = "SenderName";

        public string BccEmail { get; private set; }
        public int DigitTokenTimeToLiveMinutes { get; private set; }
        public Dictionary<string, string> Headers { get; private set; }
        public int HexadecimalTokenTimeToLiveMinutes { get; private set; }
        public string SenderEmail { get; set; }
        public string SenderName { get; set; }

        public Configuration()
        {
            DigitTokenTimeToLiveMinutes = 10; //Default
            Headers = new Dictionary<string, string>();
            HexadecimalTokenTimeToLiveMinutes = 43200; //Default
        }

        [Transaction]
        public bool SetBccEmail(string bccEmail)
        {
            if (string.IsNullOrWhiteSpace(bccEmail)) return true;
            var emailValidator = new EmailAddressAttribute();
            if (!emailValidator.IsValid(bccEmail)) return false;
            BccEmail = bccEmail;
            return true;
        }

        [Transaction]
        public void SetHeaders(string jsonDictionary, out List<string> warnings)
        {
            warnings = new List<string>();
            if (!string.IsNullOrWhiteSpace(jsonDictionary))
            {
                try
                {
                    var dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonDictionary);
                    if (dictionary == null)
                    {
                        warnings.Add("JSON deserialization resulted in a null object.");
                        return;
                    }
                    foreach (var keyValue in dictionary)
                    {
                        if (string.IsNullOrWhiteSpace(keyValue.Key))
                        {
                            warnings.Add("Null or white space header name encountered.");
                            continue;
                        }
                        if (string.IsNullOrWhiteSpace(keyValue.Value))
                        {
                            warnings.Add("Null or white space header value encountered.");
                            continue;
                        }
                        if (Headers.ContainsKey(keyValue.Key))
                        {
                            Headers[keyValue.Key] = keyValue.Value;
                        }
                        else
                        {
                            Headers.Add(keyValue.Key, keyValue.Value);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Unexpected exception configuring notification headers from JSON", ex);
                }
            }
            return;
        }

        [Transaction]
        public bool SetDigitTokenTimeToLiveMinutes(string digitTokenTimeToLiveMinutes)
        {
            if (string.IsNullOrWhiteSpace(digitTokenTimeToLiveMinutes)) return true;
            if (!int.TryParse(digitTokenTimeToLiveMinutes, out int result)) return false;
            DigitTokenTimeToLiveMinutes = result;
            return true;
        }

        [Transaction]
        public bool SetHexadecimalTokenTimeToLiveMinutes(string hexadecimalTokenTimeToLiveMinutes)
        {
            if (string.IsNullOrWhiteSpace(hexadecimalTokenTimeToLiveMinutes)) return true;
            if (!int.TryParse(hexadecimalTokenTimeToLiveMinutes, out int result)) return false;
            HexadecimalTokenTimeToLiveMinutes = result;
            return true;
        }
    }
}
