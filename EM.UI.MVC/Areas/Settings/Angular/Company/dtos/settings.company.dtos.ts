namespace settings.company {
    // DEVNOTE: This is not a good pattern at this time. Will review on a larger scope for better sharing of interfaces
    export interface ICompanyContactDto {
        /// Must be explicitly populated
        distributionGroups?: ILookupValueDto[];
        /// Must be explicitly populated
        jobTitle?: ILookupValueDto;
        id: number;
        equityHolderId: number;
        jobTitleId: number;
        distributionGroupIds: number[];
        email: string;
        phone: string;
        active: boolean;
        companyName: string;
        firstName: string;
        lastName: string;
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

    export interface IResponse<T> {
        data: T;
    }

    export interface IEquityHolderCompanyInfo {
        title: string;
    }
}