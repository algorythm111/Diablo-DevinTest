namespace settings.utilities {
    export interface IParticipantAttributes {
        category: string,
        values: string[]
    }
    export interface IRule {
        ruleUID: string,
        companyId: string,
        ruleId: string,
        applyToFRRE: boolean,
        applyToTaxFicaRE: boolean,
        ageRangeType: string,
        ageRangeFrom: number,
        ageRangeTo: number,
        yearsOfServiceType: string,
        yearsOfServiceFrom: number,
        yearsOfServiceTo: number,
        grantHoldingPeriodType: string,
        grantHoldingPeriodFrom: string,
        grantHoldingPeriodTo: string,
        companyRuleGrantTypeMappings: ICompanyRuleGrantTypeMappings[]
    }
    export interface IRuleYearMonthDay {
        ageRangeFromYear: number,
        ageRangeFromMonth: number,
        ageRangeFromDay: number,
        ageRangeToYear: number,
        ageRangeToMonth: number,
        ageRangeToDay: number,
        yearsOfServiceFromYear: number,
        yearsOfServiceFromMonth: number,
        yearsOfServiceFromDay: number,
        yearsOfServiceToYear: number,
        yearsOfServiceToMonth: number,
        yearsOfServiceToDay: number,
        grantHoldingPeriodFromYear: number,
        grantHoldingPeriodFromMonth: number,
        grantHoldingPeriodFromDay: number,
        grantHoldingPeriodToYear: number,
        grantHoldingPeriodToMonth: number,
        grantHoldingPeriodToDay: number
    }
    export interface ICompanyRuleGrantTypeMappings {
        emsAwardTypeID: number,
        awardTypeName: string,
        ruleUID: string
    }
}