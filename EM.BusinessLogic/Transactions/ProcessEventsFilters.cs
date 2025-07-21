using EM.DTO.Transactions;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessEventsFilters
    {
        public string TaxEventTypeCode { get; set; }
        public bool IsUnsuspended { get; set; }
        public string GrantNumber { get; set; }
        public DateTime? VestDateStart { get; set; }
        public DateTime? VestDateEnd { get; set; }
        public DateTime? GrantDateStart { get; set; }
        public DateTime? GrantDateEnd { get; set; }
        public DateTime? DeferredReleaseDateStart { get; set; }
        public DateTime? DeferredReleaseDateEnd { get; set; }
        public DateTime? RetirementEligibilityDateStart { get; set; }
        public DateTime? RetirementEligibilityDateEnd { get; set; }
        public DateTime? TaxationRetirementEligibilityDateStart { get; set; }
        public DateTime? TaxationRetirementEligibilityDateEnd { get; set; }
        public DateTime? RepurchaseDate { get; set; }
        public List<CustomAttributeFilterDTO> ParticipantAttributeFilters { get; set; }
        public List<CustomAttributeFilterDTO> GrantAttributeFilters { get; set; }
    }
}