declare namespace settings.company.contacts {

    export interface ICompanyContactVM extends settings.company.dtos.ICompanyContactDto {
        lastModifiedDateVm: Date;
        distributionGroups: settings.utilities.lookups.services.ILookupValueDto[];
        jobTitle: settings.utilities.lookups.services.ILookupValueDto;
        distributionGroupsDisplay: string;
        activeVm: string;
        displayName: string;
    }

    export interface ICompanyContactListVM {
        isLoaded: boolean,
        columnDefs: uic.types.IListPageColumnDefinition[],
        selectedContacts: contacts.ICompanyContactVM[],
        serverFilters: ng.IPromise<uic.types.IListPageServerFilter[]>,
        spinnerStatus: { active: boolean },
    }

    interface ICompanyContactControllerScope extends ng.IScope {
        distributionGroupsPromise: angular.IPromise<angular.IHttpResponse<settings.utilities.lookups.services.ILookupCategory>>;
        jobTitlePromise: angular.IPromise<angular.IHttpResponse<settings.utilities.lookups.services.ILookupCategory>>;
        isLoaded: boolean;
        spinnerStatus: {
            active: boolean
        };
        selectedContacts: settings.company.dtos.ICompanyContactDto[];
        actionList: uic.types.ICallbackAction[];
        dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: settings.company.dtos.ICompanyContactFilter, sort: uic.types.ISort): void;
        onClick(contact: settings.company.dtos.ICompanyContactDto): void;
        createContact(): void;
        serverFilters: ng.IPromise<uic.types.IListPageServerFilter[]>;
        columnDefs: uic.types.IListPageColumnDefinition[];
        message: string;
        jobTitles: settings.utilities.lookups.services.ILookupValueDto[];
        distributionGroups: settings.utilities.lookups.services.ILookupValueDto[];
    }

    export interface ICompanyContact {
        firstName: string;
        middleName: string;
        lastName: string;
        displayName: string;
        equityHolderCode: string;
        companyName: string;
        email: string;
        phone: string;
        isActive: boolean;
        distributionGroups: settings.utilities.lookups.services.ILookupValueDto[];
        jobTitle: settings.utilities.lookups.services.ILookupValueDto;
        equityHolderId?: number;
        id: number;
        authType: admin.documentManagement.recipients.AuthenticationType;
        isLinkedToPackageEnvelope: boolean;
        dateOfBirth?: Date;
    }

    export interface IContactDetailVM {
        contact: ICompanyContact;
        participantFilterPromise: ng.IPromise<void>;
        fetchingParticipants: boolean;
        participants: dtos.IEquityHolderDto[];
        participantFilter: string;
        isopen: boolean;
        loading: boolean;
        titles: settings.utilities.lookups.services.ILookupValueDto[];
        distributionGroups: settings.utilities.lookups.services.ILookupValueDto[];
        isNewContact: boolean;
        contactForm: ng.IFormController;
    }
    export interface IContactDetailActions {
        contactFormCallback: (form: ng.IFormController) => void;
    }
}