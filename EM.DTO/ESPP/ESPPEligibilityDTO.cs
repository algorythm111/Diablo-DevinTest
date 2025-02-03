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
        [MaskAttribute(PropertyName = MaskableProperty.TaxID)]
        public string TaxId { get; set; }

        [MaskAttribute(PropertyName = MaskableProperty.HomeAddressLine1)]
        public string AddressLine1 { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeAddressLine2)]
        public string AddressLine2 { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeAddressLine3)]
        public string AddressLine3 { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeDistrict)]
        public string DistrictOrRegion { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeCity)]
        public string City { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeState)]
        public string StateorProvinceCode { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeZipCode)]
        public string PostalCode { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeCountry)]
        public string CountryCode { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ExerciseTaxTreatment)]
        public string ExerciseTaxTreatment { get; set; }
        public string ExerciseTax { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.EmailAddress)]
        public string EmailAddress { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Relationship)]
        public string RelationshiptoCompanyCode { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Relationship)]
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
        [MaskAttribute(PropertyName = MaskableProperty.Section16Insider)]
        public string Section16Insider { get; set; }
        public int EnrollmentPeriodId{ get; set; }
        public int OfferingPeriodId { get; set; }


    }
}
