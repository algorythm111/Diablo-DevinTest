declare namespace settings.utilities.lookups.services {
    export interface ILookupCategory {
        lookupValues: ILookupValueDto[]
    }

    export interface ILookupValueDto {
        id: number;
        value: string;
        description?: string;
    }

    export interface ILookupCategoryValueDto {
        id: number;
        category: string;
        lookupValueId: number;
        value: string;
        description: string;
        parentLookupValueId: number;
        parentLookupValue: string;
    }

    const enum LookupCategories {
        Department = 2,
        JobTitle = 7,
        ExperienceGroup = 20,
        Subsidiary = 23,
        GrantPackageCode = 29,
        Beneficiaries = 37,
    }
}