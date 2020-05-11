import setttingscompanydtos = settings.company.dtos;
declare namespace settings.company.dtos {
    // DEVNOTE: This is not a good pattern at this time. Will review on a larger scope for better sharing of interfaces
    export interface ICompanyContactDto {
        id: number;
        equityHolderId: number;
        equityHolderCode: string;
        jobTitleId: number;
        distributionGroupIds: number[];
        email: string;
        phone: string;
        active: boolean;
        companyName: string;
        firstName: string;
        lastName: string;
        displayName: string;
        lastModifiedDate: string;
    }

    export interface ISort {
        sortDescending: boolean;
        sortColumn: string;
    }

    export interface ICompanyContactFilter {
        displayName: string[];
        equityHolderCode: string[];
        jobTitle: string[];
        companyName: string[];
        email: string[];
        phone: string[];
        distributionGroups: string[];
        active: string[];
    }

    export interface IEquityHolderFilter {
        equityHolderCode?: string[];
        displayName?: string[];
    }

    export interface ILookupCategory {
        lookupValues: ILookupValueDto[]
    }

    export interface ILookupValueDto {
        id: number;
        value: string;
    }

    // TODO: Move dto to appropriate location
    export interface IEquityHolderDto {
        id: number;
        displayName: string;
        equityHolderCode: string;
        displayNameAndEquityHolderCode: string;
        companyId: number;
        firstName: string;
        lastName: string;
        emailAddress: string;
        residentialAddress: IAddress;
        equityHolderCompanyInfo: IEquityHolderCompanyInfo
    }

    export interface IAddress {
        phone: string;
    }

    export interface ICompanyDto {
        companyName: string
    }

    export interface IEquityHolderCompanyInfo {
        title: string;
    }

    export interface IContact {
        firstName: string;
        lastName: string;
        company: string;
        email: string;
        phone: string;
        isActive: boolean;
        distributionGroups: setttingscompanydtos.ILookupValueDto[];
        title: setttingscompanydtos.ILookupValueDto;
        participant: setttingscompanydtos.IEquityHolderDto
    }
}