using System;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.ESPP.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEligibility : BaseEntity
    {
        public ESPPEligibilityStatus EligibilityStatus { get; set; }
        public ESPPEnrollmentPeriod EnrollmentPeriod { get; set; }
        public int EligibilityId{ get; set; }
        public int CompanyId { get; set; }
        public string Equityholdercode{ get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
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
        public ESPPEligibilityExerciseTaxTreatment ExerciseTaxTreatment { get; set; }
        public string ExerciseTax { get; set; }
        public string EmailAddress { get; set; }
        public ESPPEligibilityRelationshiptoCompany RelationshiptoCompanyCode { get; set; }
        public string RelationshiptoCompany { get; set; }
        public DateTime? HireDate { get; set; }
        public DateTime? BirthDate { get; set; }
        public string LineItem { get; set; }
        public string UserCode1 { get; set; }
        public decimal? EnrollmentNumber { get; set; }
        
        public int? ContributionGroup { get; set; }
        public DateTime? EligibilityDate { get; set; }
        public string AuthUserDefinedField1 { get; set; }
        public string AuthUserDefinedField2 { get; set; }
        public string AuthUserDefinedField3 { get; set; }
        public string AuthUserDefinedField4 { get; set; }
        public string Section16Insider { get; set; }
        public int EnrollmentPeriodId { get; set; }
        public int OfferingPeriodId { get; set; }

        [Transaction]
        public ISaveResult Save(IESPPOfferingPeriodsRepository repo, IESPPValidationRepository valRepo, int companyId, int userId)
        {
            var valResult = Validate(valRepo);
            if (valResult.IsValid)
            {
                if (Id == 0)
                {
                    return repo.AddEligibility(companyId, userId, this);
                }
                return repo.UpdateEligibilty(companyId, userId, this);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(valResult);
        }

        [Transaction]
        public ValidationResult Validate(IESPPValidationRepository repo)
        {
            var validator = new ESPPEligibilityValidator(repo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
