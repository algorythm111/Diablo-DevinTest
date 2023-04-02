using EM.DTO.Documents.Enums;
using EM.DTO.Lookup;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;

namespace EM.DTO.Companies
{
    public class CompanyContactListDTO
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
        public bool IsLinkedToPackageEnvelope { get; set; }
        public int? ContactInfoId { get; set; }
        public int? EquityHolderId { get; set; }
        public IList<LookupValueDTO> DistributionGroups { get; set; }
        public LookupValueDTO JobTitle { get; set; }
        public string CompanyName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string EquityHolderCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public DateTime? DateOfBirth { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public RecipientAuth AuthType { get; set; }
    }
}
