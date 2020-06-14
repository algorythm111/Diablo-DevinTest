declare namespace settings.util.lookups.types {
    export interface ILookupCategory {
        lookupValues: ILookupValueDto[]
    }

    export interface ILookupValueDto {
        id: number;
        value: string;
    }

    const enum LookupCategories {
        Department = 2,
        JobTitle = 7,
        ExperienceGroup = 20,
        Subsidiary = 23,
    }

    export interface ILookupService {
        getlookupListByCategoryId: (lookupCategory: LookupCategories) => ng.IHttpPromise<ILookupCategory>;
    }
}