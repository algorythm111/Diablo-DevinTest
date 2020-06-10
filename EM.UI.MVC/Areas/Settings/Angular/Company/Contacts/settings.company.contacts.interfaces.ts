declare namespace settings.company.contacts {
    export interface ICallbackAction {
        displayName: string;
        action: () => void;
        disabled: boolean;
    }

    export interface IServerFilter {
        id: string,
        value: any
    }

    export interface IColumnDefinition {
        field?: string;
        displayName?: string;
        visible?: boolean;
        filter?: {
            type: string
        };
        type?: string;
        cellFilter?: string;
        filterCellFiltered?: boolean;
        cellClass?: string;
        headerCellClass?: string;
        minWidth?: number;
        sort?: {
            direction: string;
        }
    }

    export interface ICompanyContactVM extends settings.company.dtos.ICompanyContactDto {
        lastModifiedDateVm: Date;
        distributionGroups: settings.company.dtos.ILookupValueDto[];
        jobTitle: settings.company.dtos.ILookupValueDto;
        distributionGroupsDisplay: string;
        activeVm: string;
        displayName: string;
    }

    export interface ICompanyContactGateway {
        updateContact(contactDto: dtos.ICompanyContactDto): angular.IPromise<dtos.ISaveResultOfT<dtos.ICompanyContactDto>>;
        getContacts: (pageSize: number, pageNum: number, filters: settings.company.dtos.ICompanyContactFilter, sort: settings.company.dtos.ISort) => ng.IPromise<ng.IHttpResponse<settings.company.dtos.ICompanyContactDto[]>>;
        getJobTitles: () => ng.IPromise<ng.IHttpResponse<settings.company.dtos.ILookupCategory>>;
        getDistributionGroups: () => ng.IPromise<ng.IHttpResponse<settings.company.dtos.ILookupCategory>>;
        getEquityHolders: (filters: settings.company.dtos.IEquityHolderFilter, pageSize: number) => ng.IPromise<ng.IHttpResponse<settings.company.dtos.IEquityHolderDto[]>>;
        getEquityHolder: (id: number) => ng.IPromise<settings.company.dtos.IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<settings.company.dtos.ICompanyDto>;
        createContact: (contact: settings.company.dtos.ICompanyContactDto) => ng.IPromise<dtos.ISaveResultOfT<dtos.ICompanyContactDto>>;
        deleteContact: (id: number) => ng.IHttpPromise<void>;
        getContact: (id: number) => ng.IHttpPromise<dtos.ICompanyContactDto>;
    }

    export interface ICompanyContactListVM {
        isLoaded: boolean,
        columnDefs: contacts.IColumnDefinition[],
        selectedContacts: contacts.ICompanyContactVM[],
        serverFilters: ng.IPromise<contacts.IServerFilter[]>,
        spinnerStatus: { active: boolean },
        jobTitlePromise: ng.IHttpPromise<settings.company.dtos.ILookupCategory>,
        distributionGroupsPromise: ng.IHttpPromise<settings.company.dtos.ILookupCategory>,
    }

    export interface ICompanyContactListControllerService {
        deleteSelectedContacts(listVm: ICompanyContactListVM, refreshAfterDelCallback: () => void);
        getViewModel(): ICompanyContactListVM;
        dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort, vm: ICompanyContactListVM) => void;
        mapContactToVM: (contact: settings.company.dtos.ICompanyContactDto, distributionGroups: settings.company.dtos.ILookupValueDto[], jobTitles: settings.company.dtos.ILookupValueDto[]) => ICompanyContactVM;
    }

    export interface ICompanyContactService {
        updateContact(contactDto: dtos.ICompanyContactDto): angular.IPromise<dtos.ICompanyContactDto>
        getContact: (id: number) => ng.IHttpPromise<dtos.ICompanyContactDto>;
        getContacts: (pageSize: number, pageNum: number, filters: settings.company.dtos.ICompanyContactFilter, sort: settings.company.dtos.ISort) => ng.IHttpPromise<settings.company.dtos.ICompanyContactDto[]>;
        getJobTitles: () => ng.IHttpPromise<settings.company.dtos.ILookupCategory>;
        getDistributionGroups: () => ng.IHttpPromise<settings.company.dtos.ILookupCategory>;
        getEquityHolders: (filters: string) => ng.IPromise<settings.company.dtos.IEquityHolderDto[]>;
        getEquityHolder: (id: number) => ng.IPromise<settings.company.dtos.IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<settings.company.dtos.ICompanyDto>;
        createContact: (contact: settings.company.dtos.ICompanyContactDto) => ng.IPromise<dtos.ICompanyContactDto>;
        deleteContact: (id: number) => ng.IHttpPromise<void>;
    }

    interface ICompanyContactControllerScope extends ng.IScope {
        distributionGroupsPromise: angular.IPromise<angular.IHttpResponse<settings.company.dtos.ILookupCategory>>;
        jobTitlePromise: angular.IPromise<angular.IHttpResponse<settings.company.dtos.ILookupCategory>>;
        isLoaded: boolean;
        spinnerStatus: {
            active: boolean
        };
        selectedContacts: settings.company.dtos.ICompanyContactDto[];
        actionList: ICallbackAction[];
        dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: settings.company.dtos.ICompanyContactFilter, sort: settings.company.dtos.ISort): void;
        onClick(contact: settings.company.dtos.ICompanyContactDto): void;
        createContact(): void;
        serverFilters: ng.IPromise<IServerFilter[]>;
        columnDefs: IColumnDefinition[];
        message: string;
        jobTitles: settings.company.dtos.ILookupValueDto[];
        distributionGroups: settings.company.dtos.ILookupValueDto[];
    }

    export interface IContact {
        firstName: string;
        lastName: string;
        company: string;
        email: string;
        phone: string;
        isActive: boolean;
        distributionGroups: dtos.ILookupValueDto[];
        title: dtos.ILookupValueDto;
        participant: dtos.IEquityHolderDto;
        id: number;
        authType: admin.documentManagement.recipients.AuthenticationType;
    }

    export interface IContactDetailVM {
        contact: IContact;
        participantFilterPromise: ng.IPromise<void>;
        fetchingParticipants: boolean;
        participants: dtos.IEquityHolderDto[];
        participantFilter: string;
        isopen: boolean;
        loading: boolean;
        titles: dtos.ILookupValueDto[];
        distributionGroups: dtos.ILookupValueDto[];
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