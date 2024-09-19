using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Web.Http;
using System.Web.Http.Description;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    [RoutePrefix("customimport")]
    public class CustomImportController : BaseController
    {
        public CustomImportController()
        {
        }

        /// <summary>
        /// Gets the list of mapping fields for demographic import
        /// </summary>
        /// <returns>List of Demographic Mapping Fields</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("demographicMappingFields")]
        [ResponseType(typeof(GetDemographicMappingFieldsResponse))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetDemographicMappingFields()
        {
            return Request.CreateResponse(HttpStatusCode.OK, new GetDemographicMappingFieldsResponse
            {
                DemographicMappingFields = new List<DemographicMappingField>
                {
                    new DemographicMappingField
                    {
                        Id = 1,
                        FieldName = "Equityholder Code",
                        Type = "Alphanumeric",
                        IsRequired = true,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 2,
                        FieldName = "Tax ID",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 3,
                        FieldName = "First Name",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 4,
                        FieldName = "Middle Name",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 5,
                        FieldName = "Last Name",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 6,
                        FieldName = "Owner Name",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 7,
                        FieldName = "Current Address line1",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 8,
                        FieldName = "Current Address line2",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 9,
                        FieldName = "Current Address line3",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 10,
                        FieldName = "Current District or Region",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 11,
                        FieldName = "Current City",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 12,
                        FieldName = "Current State or Province",
                        Type = "Alphanumeric",
                        IsRequired = true,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 13,
                        FieldName = "Current Postal Code",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 14,
                        FieldName = "Current Country",
                        Type = "Alphanumeric",
                        IsRequired = true,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 15,
                        FieldName = "Current Office Phone Number",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 16,
                        FieldName = "Current Home Phone Number",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 17,
                        FieldName = "Current Cell phone",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 18,
                        FieldName = "Current Fax Phone",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 19,
                        FieldName = "Current Email Address",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 20,
                        FieldName = "Relationship to Company",
                        Type = "Alphanumeric",
                        IsRequired = true,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 21,
                        FieldName = "Date Relationship Started",
                        Type = "Date",
                        IsRequired = true,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 22,
                        FieldName = "Termination Date",
                        Type = "Date",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 23,
                        FieldName = "Termination Type",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 24,
                        FieldName = "Currently a Blackout Insider",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 25,
                        FieldName = "Currently an Officer",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 26,
                        FieldName = "Currently an Director",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 27,
                        FieldName = "Currently a Named Executive",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 28,
                        FieldName = "Currently more than 10% Shareholder",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 29,
                        FieldName = "Citizen Country Code",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 30,
                        FieldName = "Compensation Source Country",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 31,
                        FieldName = "Expatriate Tax Status",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 32,
                        FieldName = "Current Job Title",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 33,
                        FieldName = "Current Department",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 34,
                        FieldName = "Current Section",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 35,
                        FieldName = "Current Branch",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 36,
                        FieldName = "Current Exercise Tax Treatment",
                        Type = "Alphanumeric",
                        IsRequired = true,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 37,
                        FieldName = "Date of Birth",
                        Type = "Date",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 38,
                        FieldName = "Line Item",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 39,
                        FieldName = "Current Subsidiary",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 40,
                        FieldName = "Home Country",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 41,
                        FieldName = "Host Country",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 42,
                        FieldName = "Annual Salary",
                        Type = "Numeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 43,
                        FieldName = "Retirement Eligibility Date",
                        Type = "Date",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 44,
                        FieldName = "Section 16 Insider",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 45,
                        FieldName = "Suspend Vest Upon Term",
                        Type = "Char",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 46,
                        FieldName = "Participant Comment",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 47,
                        FieldName = "Transfer Agent's Account Number",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 48,
                        FieldName = "NickName",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 49,
                        FieldName = "Security Holder Group",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 50,
                        FieldName = "Experience Group",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 51,
                        FieldName = "User Code 1",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 52,
                        FieldName = "User Code 2",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 53,
                        FieldName = "User Code 3",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 54,
                        FieldName = "User Code 4",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 55,
                        FieldName = "User Code 5",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 56,
                        FieldName = "User Code 6",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 57,
                        FieldName = "User Code 7",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 58,
                        FieldName = "User Code 8",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 59,
                        FieldName = "User Code 9",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 60,
                        FieldName = "User Code 10",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 61,
                        FieldName = "Tax Withholdings Tax Item Code",
                        Type = "Alphanumeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 62,
                        FieldName = "Tax Withholdings Tax Year",
                        Type = "Numeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 63,
                        FieldName = "Tax Withholding Amount",
                        Type = "Numeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 64,
                        FieldName = "Compensation Tax Year",
                        Type = "Numeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 65,
                        FieldName = "Compensation Amount",
                        Type = "Numeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 66,
                        FieldName = "Supplemental Tax Year",
                        Type = "Numeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                    new DemographicMappingField
                    {
                        Id = 67,
                        FieldName = "Supplemental Amount",
                        Type = "Numeric",
                        IsRequired = false,
                        IsParticipantAttribute = false,
                    },
                }
            });
        }
    }

    public class GetDemographicMappingFieldsResponse
    {
        public IEnumerable<DemographicMappingField> DemographicMappingFields { get; set; }
    }

    public class DemographicMappingField
    {
        public int Id { get; set; }
        public string FieldName { get; set; }
        public string Type { get; set; }
        public bool IsRequired { get; set; }
        public bool IsParticipantAttribute { get; set; }
    }
}
