declare namespace settings.utilities.lookups.services {
    export interface ILookupCategory {
        lookupValues: ILookupValueDto[]
    }

    export interface ILookupValueDto {
        id: number;
        value: string;
        description?: string;
    }

    const enum LookupCategories {
        Department = 2,
        JobTitle = 7,
        ExperienceGroup = 20,
        Subsidiary = 23,
        GrantPackageCode = 29,
    }

    export interface ILookupService {
        getlookupListByCategoryId: (lookupCategory: LookupCategories) => ng.IHttpPromise<ILookupCategory>;
    }

    export interface ILookupGateway{
        getlookupListByCategoryId: (lookupCategoryId: number) => ng.IHttpPromise<ILookupCategory>;
    }
}