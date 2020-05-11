import settingscompanycontacts = settings.company.contacts;
declare namespace settings.company.contacts {
    interface IListAction {
        displayName: string;
        action: () => void;
        disabled: boolean;
    }

    interface IServerFilter {
        id: string,
        value: any
    }

    interface IColumnDefinition {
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

    interface ICompanyContactVM extends setttingscompanydtos.ICompanyContactDto {
        lastModifiedDateVm: Date;
        distributionGroups: setttingscompanydtos.ILookupValueDto[];
        jobTitle: setttingscompanydtos.ILookupValueDto;
        distributionGroupsDisplay: string;
    }

    export interface ICompanyContactGateway {
        getContacts: (pageSize: number, pageNum: number, filters: Map<string, string[]>, sort: setttingscompanydtos.ISort) => ng.IPromise<ng.IHttpResponse<setttingscompanydtos.ICompanyContactDto[]>>;
        getJobTitles: () => ng.IPromise<ng.IHttpResponse<setttingscompanydtos.ILookupCategory>>;
        getDistributionGroups: () => ng.IPromise<ng.IHttpResponse<setttingscompanydtos.ILookupCategory>>;
        getEquityHolders: (filters: Map<string, string[]>, pageSize: number) => ng.IPromise<ng.IHttpResponse<setttingscompanydtos.IEquityHolderDto[]>>;
        getEquityHolder: (id: number) => ng.IPromise<setttingscompanydtos.IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<setttingscompanydtos.ICompanyDto>;
        createContact: (contact: setttingscompanydtos.ICompanyContactDto) => ng.IPromise<setttingscompanydtos.ICompanyContactDto>;
    }

    export interface ICompanyContactListControllerService {
        configure: ($scope: ICompanyContactControllerScope) => void;
        dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: setttingscompanydtos.ISort, $scope: ICompanyContactControllerScope) => void;
        onClick: (contact: setttingscompanydtos.ICompanyContactDto) => void;
        createContact: () => void;
        mapContactToVM: (contact: setttingscompanydtos.ICompanyContactDto, distributionGroups: setttingscompanydtos.ILookupValueDto[], jobTitles: setttingscompanydtos.ILookupValueDto[]) => ICompanyContactVM;
    }

    export interface ICompanyContactService {
        getContacts: (pageSize: number, pageNum: number, filters: Map<string, string[]>, sort: setttingscompanydtos.ISort) => ng.IPromise<ng.IHttpResponse<setttingscompanydtos.ICompanyContactDto[]>>;
        getJobTitles: () => ng.IPromise<ng.IHttpResponse<setttingscompanydtos.ILookupCategory>>;
        getDistributionGroups: () => ng.IPromise<ng.IHttpResponse<setttingscompanydtos.ILookupCategory>>;
        getEquityHolders: (filters: string) => ng.IPromise<setttingscompanydtos.IEquityHolderDto[]>;
        getEquityHolder: (id: number) => ng.IPromise<setttingscompanydtos.IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<setttingscompanydtos.ICompanyDto>;
        createContact: (contact: setttingscompanydtos.ICompanyContactDto) => ng.IPromise<setttingscompanydtos.ICompanyContactDto>;
    }

    interface ICompanyContactControllerScope extends ng.IScope {
        distributionGroupsPromise: angular.IPromise<angular.IHttpResponse<setttingscompanydtos.ILookupCategory>>;
        jobTitlePromise: angular.IPromise<angular.IHttpResponse<setttingscompanydtos.ILookupCategory>>;
        isLoaded: boolean;
        spinnerStatus: {
            active: boolean
        };
        selectedContacts: setttingscompanydtos.ICompanyContactDto[];
        actionList: IListAction[];
        dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: Map<string, string[]>, sort: string[]): void;
        onClick(contact: setttingscompanydtos.ICompanyContactDto): void;
        createContact(): void;
        serverFilters: ng.IPromise<IServerFilter[]>;
        columnDefs: IColumnDefinition[];
        message: string;
        jobTitles: setttingscompanydtos.ILookupValueDto[];
        distributionGroups: setttingscompanydtos.ILookupValueDto[];
    }

    interface ICreateContactControllerService {
        save: (contact: settings.company.dtos.IContact,
            uiAlertsService: any,
            validationService: any,
            contactForm: ng.IFormController) => ng.IPromise<settings.company.dtos.ICompanyContactDto>;
    }
}