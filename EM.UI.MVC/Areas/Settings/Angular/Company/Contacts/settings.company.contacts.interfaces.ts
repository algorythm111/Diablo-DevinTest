declare namespace settings.company.contacts {

    export interface ICompanyContactVM extends settings.company.dtos.ICompanyContactDto {
        lastModifiedDateVm: Date;
        distributionGroups: settings.utilities.lookups.services.ILookupValueDto[];
        jobTitle: settings.utilities.lookups.services.ILookupValueDto;
        distributionGroupsDisplay: string;
        activeVm: string;
        displayName: string;
    }

    export interface ICompanyContactGateway {
        updateContact(contactDto: dtos.ICompanyContactDto): angular.IPromise<ISaveResultOfT<dtos.ICompanyContactDto>>;
        getContacts: (pageSize: number, pageNum: number, filters: settings.company.dtos.ICompanyContactFilter, sort: uic.types.ISort) => ng.IPromise<ng.IHttpResponse<settings.company.dtos.ICompanyContactDto[]>>;
        getJobTitles: () => ng.IPromise<ng.IHttpResponse<settings.utilities.lookups.services.ILookupCategory>>;
        getDistributionGroups: () => ng.IPromise<ng.IHttpResponse<settings.utilities.lookups.services.ILookupCategory>>;
        getEquityHolders: (filters: settings.company.dtos.IEquityHolderFilter, pageSize: number) => ng.IPromise<ng.IHttpResponse<settings.company.dtos.IEquityHolderDto[]>>;
        getEquityHolder: (id: number) => ng.IPromise<settings.company.dtos.IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<settings.company.dtos.ICompanyDto>;
        createContact: (contact: settings.company.dtos.ICompanyContactDto) => ng.IPromise<ISaveResultOfT<dtos.ICompanyContactDto>>;
        deleteContact: (id: number) => ng.IHttpPromise<void>;
        getContact: (id: number) => ng.IHttpPromise<dtos.ICompanyContactDto>;
    }

    export interface ICompanyContactListVM {
        isLoaded: boolean,
        columnDefs: uic.types.IListPageColumnDefinition[],
        selectedContacts: contacts.ICompanyContactVM[],
        serverFilters: ng.IPromise<uic.types.IListPageServerFilter[]>,
        spinnerStatus: { active: boolean },
        jobTitlePromise: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>,
        distributionGroupsPromise: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>,
    }

    export interface ICompanyContactListControllerService {
        deleteSelectedContacts(listVm: ICompanyContactListVM, refreshAfterDelCallback: () => void);
        getViewModel(): ICompanyContactListVM;
        dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort, vm: ICompanyContactListVM) => void;
        mapContactToVM: (contact: settings.company.dtos.ICompanyContactDto, distributionGroups: settings.utilities.lookups.services.ILookupValueDto[], jobTitles: settings.utilities.lookups.services.ILookupValueDto[]) => ICompanyContactVM;
    }

    export interface ICompanyContactService {
        updateContact(contactDto: dtos.ICompanyContactDto): angular.IPromise<dtos.ICompanyContactDto>
        getContact: (id: number) => ng.IHttpPromise<dtos.ICompanyContactDto>;
        getContacts: (pageSize: number, pageNum: number, filters: settings.company.dtos.ICompanyContactFilter, sort: uic.types.ISort) => ng.IHttpPromise<settings.company.dtos.ICompanyContactDto[]>;
        getJobTitles: () => ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
        getDistributionGroups: () => ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
        getEquityHolders: (filters: string) => ng.IPromise<settings.company.dtos.IEquityHolderDto[]>;
        getEquityHolder: (id: number) => ng.IPromise<settings.company.dtos.IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<settings.company.dtos.ICompanyDto>;
        createContact: (contact: settings.company.dtos.ICompanyContactDto) => ng.IPromise<dtos.ICompanyContactDto>;
        deleteContact: (id: number) => ng.IHttpPromise<void>;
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

    export interface IContact {
        firstName: string;
        lastName: string;
        company: string;
        email: string;
        phone: string;
        cellPhone: string;
        isActive: boolean;
        distributionGroups: settings.utilities.lookups.services.ILookupValueDto[];
        title: settings.utilities.lookups.services.ILookupValueDto;
        participant: dtos.IEquityHolderDto;
        id: number;
        authType: admin.documentManagement.recipients.AuthenticationType;
        isLinkedToPackageEnvelope: boolean;
        
    }

    export interface IContactDetailVM {
        contact: IContact;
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

    interface IContactDetailControllerService {
        getExistingContactVm(contactId: number): ng.IPromise<IContactDetailVM>;
        getBlankContactVm(): ng.IPromise<IContactDetailVM>;
        save: (vm: IContactDetailVM,
            validationService: any,
            contactForm: ng.IFormController) => ng.IPromise<IContact>;
        update: (vm: IContactDetailVM,
            validationService: any,
            contactForm: ng.IFormController) => ng.IPromise<IContact>;
    }
}