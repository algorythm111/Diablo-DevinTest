declare interface MobilityTaxItem {
    id?: number;
    calculatedMobilityPercentage?: number;
    fromDate?: Date;
    manualMobilityPercentage?: number;
    taxGroup?: LookupValue;
    toDate?: Date;
}

declare interface MobilityTaxationForm extends ng.IFormController, MobilityTaxItem {}

declare type MobilitySetting = 1 | 2;
