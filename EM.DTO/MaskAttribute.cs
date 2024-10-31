using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace EM.DTO
{
    public class MaskAttribute : Attribute
    {
        public MaskableProperty PropertyName { get; set; }
    }

    public enum MaskableProperty
    {
        FirstName, LastName,
        MiddleName,
        ParticipantId,
        OwnerName,
        DisplayName,
        NickName,
        TaxID,
        ReferenceField,
        BirthDate,
        RetirementEligibilityDate,
        TransferAgentAccountNumber,
        SecurityOwnerCategory,
        SecurityOwnerGroup,
        CompensationSource,
        CompensationSourceAsOfDate,
        Citizenship,
        CitizenshipAsOfDate,
        ExerciseTaxTreatment,
        ExerciseTaxTreatmentAsOfDate,
        Status,
        StatusAsOfDate,
        TerminationReason,
        Relationship,
        RelationshipAsOfDate,
        HomeCountry,
        HomeCountryAsOfDate,
        Is10b51,
        Is10b51AsOfDate,
        ExpatriateTaxStatus,
        ExpatriateTaxStatusAsOfDate,
        HostCountry,
        HostCountryAsOfDate,
        AnnualSalary,
        AnnualSalaryAsOfDate,
        Comments
    }
}
