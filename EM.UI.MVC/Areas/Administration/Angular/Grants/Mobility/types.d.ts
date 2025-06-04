declare interface MobilityTaxItem {
    id?: number;
    segmentNumber: number;
    calculatedMobility?: number;
    fromDate?: Date;
    grantId?: number;
    manualMobility?: number;
    rsAwardId?: number;
    taxGroupLookupId?: number;
    taxGroupName?: string;
    toDate?: Date;
    vestDate?: string;
    numerator?: number;
    denominator?: number;
    mobilitySettingType?: number;
}

declare interface MobilityTaxationForm extends ng.IFormController {
    fromDate: ng.INgModelController & Date;
    manualMobilityPercentage: ng.INgModelController & number;
    taxGroup: ng.INgModelController & LookupValue;
    toDate: ng.INgModelController & Date;
}

/**
 * 1 = 'Use Vest Dates'
 * 2 = 'Use Grant Life'
 */
declare type MobilitySetting = 1 | 2;
