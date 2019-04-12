using System;
using EM.BusinessLogic.Connectors.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EM.BusinessLogic.Connectors
{
    public class FilterConfigurationDefinition
    {
        public string Type { get; set; }
        public object Filter { get; set; }
        public object SiteID { get; set; }
        public string Format { get; set; }
        public string HeaderFooter { get; set; }
        public string Schedule { get; set; }
        public string HolidayProcessing { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? ConnectorCompanyFileId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FileName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FileTypeName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ScheduleType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ScheduleDay { get; set; }
        public string UseDateRangeLookback { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StartDateTime { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LookBackDateTime { get; set; }
        public string FileID { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FileStartRange { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FileEndRange { get; set; }
        [JsonIgnore]
        public bool IsValid { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<string> AllowedSiteIds { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public FilterConfigurationDefinition DefaultFilter { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public FilterConfigurationDefinition DefaultConfiguration { get; set; }
        public ISaveResult Save(int companyId, int userId, ConnectorCompanyProfile connector, IConnectorRepository repo, FilterConfigurationDefinition filterConfigurations)
        {
            var validationResult = Validate();
            if (IsValid)
            {
                return repo.CreateUpdateFilterConfiguration(companyId, userId, connector, filterConfigurations);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }
        public ValidationResult Validate()
        {
            var validator = new FilterConfigurationValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
