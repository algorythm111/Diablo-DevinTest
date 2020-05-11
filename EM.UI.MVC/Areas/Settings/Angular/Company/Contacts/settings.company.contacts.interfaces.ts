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

    export interface ICompanyContactVM extends setttingscompanydtos.ICompanyContactDto {
        lastModifiedDateVm: Date;
        distributionGroups: setttingscompanydtos.ILookupValueDto[];
        jobTitle: setttingscompanydtos.ILookupValueDto;
        distributionGroupsDisplay: string;
        activeVm: string;
    }

    export interface ICompanyContactGateway {
        getContacts: (pageSize: number, pageNum: number, filters: settings.company.dtos.ICompanyContactFilter, sort: settings.company.dtos.ISort) => ng.IPromise<ng.IHttpResponse<setttingscompanydtos.ICompanyContactDto[]>>;
        getJobTitles: () => ng.IPromise<ng.IHttpResponse<setttingscompanydtos.ILookupCategory>>;
        getDistributionGroups: () => ng.IPromise<ng.IHttpResponse<setttingscompanydtos.ILookupCategory>>;
        getEquityHolders: (filters: settings.company.dtos.IEquityHolderFilter, pageSize: number) => ng.IPromise<ng.IHttpResponse<setttingscompanydtos.IEquityHolderDto[]>>;
        getEquityHolder: (id: number) => ng.IPromise<setttingscompanydtos.IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<setttingscompanydtos.ICompanyDto>;
        createContact: (contact: setttingscompanydtos.ICompanyContactDto) => ng.IPromise<setttingscompanydtos.ICompanyContactDto>;
    }

    export interface ICompanyContactListControllerService {
        configure: ($scope: any) => void;
        dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort, $scope: any) => void;
        onClick: (contact: setttingscompanydtos.ICompanyContactDto) => void;
        createContact: () => void;
        mapContactToVM: (contact: setttingscompanydtos.ICompanyContactDto, distributionGroups: setttingscompanydtos.ILookupValueDto[], jobTitles: setttingscompanydtos.ILookupValueDto[]) => ICompanyContactVM;
    }

    export interface ICompanyContactService {
        getContacts: (pageSize: number, pageNum: number, filters: settings.company.dtos.ICompanyContactFilter, sort: settings.company.dtos.ISort) => ng.IPromise<ng.IHttpResponse<setttingscompanydtos.ICompanyContactDto[]>>;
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
        dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: settings.company.dtos.ICompanyContactFilter, sort: settings.company.dtos.ISort): void;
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