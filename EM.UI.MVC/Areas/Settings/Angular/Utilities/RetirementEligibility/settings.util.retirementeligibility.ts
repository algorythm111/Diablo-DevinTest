namespace settings.utilities {
    export interface IParticipantAttributes {
        participantAttributeName: string,
        participantAttributeValues: any[],
        participantAttributeDropdownValues?: IParticipantAttributeValueDetails[];
        participantAttributeId: number,
        categoryDetails?: ICategoryDetails[];
    }
    export interface ICategoryDetails {
        id: number;
        name: string;
    }
    export interface IParticipantAttributeValueDetails {
        disabled: boolean;
        equityHolderAttributeValue: string;
    }
    export interface IRule {
        //Qualification
        ruleUID: string,
        companyId: string,
        ruleId: string,
        applyToFRRE: boolean,
        applyToTaxationRE: boolean,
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
        grantDateSelectionType: string,
        grantDate: Date,
        //Derivation
        ageRangeTypeDerivation: string,
        ageRangeDerivation: number,
        yearsOfServiceDerivation: number,
        yearsOfServiceTypeDerivation: string,
        grantHoldingPeriodTypeDerivation: string,
        grantHoldingPeriodDerivation: number,
        participantAttributes: IParticipantAttributes[]
      }
    export interface ICompanyRuleGrantTypeMappings {
        emsAwardTypeID: number,
        awardTypeName: string,
        ruleUID: string
    }
    export interface IType {
        key: string,
        value: string,
        placeholder: string
    }
}