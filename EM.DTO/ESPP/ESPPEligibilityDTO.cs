using System;
using EM.DTO.Equityholders;

namespace EM.DTO.ESPP
{
    public class ESPPEligibilityDTO
    {
        public ESPPEnrollmentPeriodsDTO EnrollmentPeriod { get; set; }
        public int Id { get; set; }
        public int EligibilityId { get; set; }
        public int CompanyId { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string Equityholdercode { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.FirstName)]
        public string FirstName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.MiddleName)]
        public string MiddleName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.LastName)]
        public string LastName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.OwnerName)]
        public string OwnerName { get; set; }
        public string TaxId { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine3 { get; set; }
        public string DistrictOrRegion { get; set; }
        public string City { get; set; }
        public string StateorProvinceCode { get; set; }
        public string PostalCode { get; set; }
        public string CountryCode { get; set; }
        public string ExerciseTaxTreatment { get; set; }
        public string ExerciseTax { get; set; }
        public string EmailAddress { get; set; }
        public string RelationshiptoCompanyCode { get; set; }
        public string RelationshiptoCompany { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HireDate)]
        public DateTime? HireDate { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.BirthDate)]
        public DateTime? BirthDate { get; set; }
        public string LineItem { get; set; }
        public string UserCode1 { get; set; }
        public decimal? EnrollmentNumber { get; set; }
        public string EligibilityStatus { get; set; }
        public int? ContributionGroup { get; set; }
        public DateTime? EligibilityDate { get; set; }
        public string AuthUserDefinedField1 { get; set; }
        public string AuthUserDefinedField2 { get; set; }
        public string AuthUserDefinedField3 { get; set; }
        public string AuthUserDefinedField4 { get; set; }
        public string Section16Insider { get; set; }
        public int EnrollmentPeriodId{ get; set; }
        public int OfferingPeriodId { get; set; }


    }
}
