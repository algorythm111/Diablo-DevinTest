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
        cellPhone: string;
        active: boolean;
        companyName: string;
        firstName: string;
        lastName: string;
        lastModifiedDate: string;
        authType: string;
        authTypeDetails: IEnumDetail<admin.documentManagement.recipients.AuthenticationType>;
        isLinkedToPackageEnvelope: boolean;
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
        authType: string[];
    }

    export interface IEquityHolderFilter {
        equityHolderCode?: string[];
        displayName?: string[];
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
        equityHolderCompanyInfo: IEquityHolderCompanyInfo;
    }

    export interface IAddress {
        phone: string;
        cellPhone: string;
    }

    export interface ICompanyDto {
        companyName: string
    }

    export interface IEquityHolderCompanyInfo {
        title: string;
        relationship: string;
        status: string;
    }
}