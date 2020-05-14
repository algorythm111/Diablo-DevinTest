declare namespace settings.company.contacts {
    export interface IListAction {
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
    }

    export interface ICompanyContactVM extends settings.company.dtos.ICompanyContactDto {
        lastModifiedDateVm: Date;
        distributionGroups: settings.company.dtos.ILookupValueDto[];
        jobTitle: settings.company.dtos.ILookupValueDto;
        distributionGroupsDisplay: string;
        activeVm: string;
    }

    export interface ICompanyContactGateway {
        getContacts: (pageSize: number, pageNum: number, filters: settings.company.dtos.ICompanyContactFilter, sort: settings.company.dtos.ISort) => ng.IPromise<ng.IHttpResponse<settings.company.dtos.ICompanyContactDto[]>>;
        getJobTitles: () => ng.IPromise<ng.IHttpResponse<settings.company.dtos.ILookupCategory>>;
        getDistributionGroups: () => ng.IPromise<ng.IHttpResponse<settings.company.dtos.ILookupCategory>>;
        getEquityHolders: (filters: settings.company.dtos.IEquityHolderFilter, pageSize: number) => ng.IPromise<ng.IHttpResponse<settings.company.dtos.IEquityHolderDto[]>>;
        getEquityHolder: (id: number) => ng.IPromise<settings.company.dtos.IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<settings.company.dtos.ICompanyDto>;
        createContact: (contact: settings.company.dtos.ICompanyContactDto) => ng.IPromise<settings.company.dtos.ICompanyContactDto>;
        deleteContact: (id: number) => ng.IHttpPromise<void>;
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
        getViewModel(): ICompanyContactListVM;
        dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort, $scope: ICompanyContactListVM) => void;
        onClick: (contact: settings.company.dtos.ICompanyContactDto) => void;
        createContact: () => void;
        mapContactToVM: (contact: settings.company.dtos.ICompanyContactDto, distributionGroups: settings.company.dtos.ILookupValueDto[], jobTitles: settings.company.dtos.ILookupValueDto[]) => ICompanyContactVM;
    }

    export interface ICompanyContactService {
        getContacts: (pageSize: number, pageNum: number, filters: settings.company.dtos.ICompanyContactFilter, sort: settings.company.dtos.ISort) => ng.IHttpPromise<settings.company.dtos.ICompanyContactDto[]>;
        getJobTitles: () => ng.IHttpPromise<settings.company.dtos.ILookupCategory>;
        getDistributionGroups: () => ng.IHttpPromise<settings.company.dtos.ILookupCategory>;
        getEquityHolders: (filters: string) => ng.IPromise<settings.company.dtos.IEquityHolderDto[]>;
        getEquityHolder: (id: number) => ng.IPromise<settings.company.dtos.IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<settings.company.dtos.ICompanyDto>;
        createContact: (contact: settings.company.dtos.ICompanyContactDto) => ng.IPromise<settings.company.dtos.ICompanyContactDto>;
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
        actionList: IListAction[];
        dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: settings.company.dtos.ICompanyContactFilter, sort: settings.company.dtos.ISort): void;
        onClick(contact: settings.company.dtos.ICompanyContactDto): void;
        createContact(): void;
        serverFilters: ng.IPromise<IServerFilter[]>;
        columnDefs: IColumnDefinition[];
        message: string;
        jobTitles: settings.company.dtos.ILookupValueDto[];
        distributionGroups: settings.company.dtos.ILookupValueDto[];
    }

    interface ICreateContactControllerService {
        save: (contact: settings.company.dtos.IContact,
            uiAlertsService: any,
            validationService: any,
            contactForm: ng.IFormController) => ng.IPromise<settings.company.dtos.ICompanyContactDto>;
    }
}