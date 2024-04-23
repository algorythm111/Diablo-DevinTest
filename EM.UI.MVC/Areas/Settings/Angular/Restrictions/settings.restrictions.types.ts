namespace settings.restrictions {
    export interface IMaskingEntity {
        id: number;
        name: string;
        selected: boolean;
    }

    export interface IFilteringEntity {
        id: number;
        name: string;
        selected: boolean;
    }

    export interface Data {
        filters: IFilter[]
        attrCategory: IAttributeCategory[]
        staticattrCategory: IStaticCategory[]
    }

    export interface IFilter {
        filterId: number
        filterName: string
    }

    export interface IAttributeCategory {
        attributeCategoryId: number
        attributeCategoryName: string
    }

    export interface IStaticCategory {
        id: number
        fieldName: string
        fieldType: string
        fieldSourceId: number
    }
}