namespace settings.utilities {
    export interface IParticipantAttributes {
        category: string,
        values: string[]
    }
    export interface IRule {
        //Qualification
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
        grantHoldingPeriodFrom: number,
        grantHoldingPeriodTo: number,
        companyRuleGrantTypeMappings: ICompanyRuleGrantTypeMappings[],

        //Derivation
        ageRangeTypeDerivation: string,
        ageRangeDerivation: number,
        yearsOfServiceDerivation: number,
        yearsOfServiceTypeDerivation: string,
        grantHoldingPeriodTypeDerivation: string,
        grantHoldingPeriodDerivation: number
      }
    export interface ICompanyRuleGrantTypeMappings {
        emsAwardTypeID: number,
        awardTypeName: string,
        ruleUID: string
    }
    export interface IYearMonthDay {
        key: string,
        value: string,
        placeholder: string
    }
}