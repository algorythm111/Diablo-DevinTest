interface UserAccount {
    id: number;
    loginId: string;
    displayLoginId: string;
    name: string;
    password: string;
    notUserAtLarge: boolean;
    roleName: string;
    securityLevel: string;
    upperName: string;
    lastLogin: Date;
    ssoEnabled: string;
    companyId: number;
    equityholderCode: string;
    status: string;
    passwordChangeEnabled: boolean;
    userAtLarge: string;
    changeSecurityLevel: string;
    passwordMustChange: string;
    accountDisabled: string;
    accountPermanentDisabled: string;

    actualPassword: string;
    accountDisabledStatus: string;

}

interface TaxItem {
    id: number;
    name: string;
    code: string;
    defaultTaxItem: boolean;
    defaultTaxResidualItem: boolean;
    isFICAMedicare: boolean;
    country: string;
    stateOrProvince: string;
    district: string;
    city: string;
    roundingRule: string; // enum
    applyTo: string; //enum
    precision: number;
    minAnnualSupplementalCompensation: number;
    maxAnnualSupplementalCompensation: number;
    brokerJurisdictionId: number;
    taxType: string;
    nameForTransactionTypes: string;
    mostRecentRateOrAmount: string;
    withholdingSalaryLimit: string;
    isoCurrencyCode: number;
    taxItemRates: TaxItemRate[];
    taxItemEffectiveDate: Date;
    taxGroups: LookupValue[];

    brokerJurisdictionDesc: string;
}

interface TaxItemRate {
    taxItemId: number;
    effectiveDate: Date;
    rate: number;
    rateOrAmountCode: string;
    annualSalaryLimit?: number;

    withholdingSalaryLimit?: number;
}

interface LookupValue {
    id: number;
    value: string;
    description?: string;
    parentLookupValue?: LookupValue;
}

/** This is LookupCategoryDomain / LookupCategoryDTO */
interface LookupCategory {
    id: number;
    category: string;
    lookupValues: LookupValue[];
    isValues: boolean;
    parentLookupCategory: LookupCategory;
}