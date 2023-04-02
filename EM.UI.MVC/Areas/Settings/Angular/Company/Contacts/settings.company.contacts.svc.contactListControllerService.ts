namespace settings.company.contacts {

    export class CompanyContactListControllerService {

        static readonly $inject = [
            "settings.company.contacts.contactService",
            "uiAlertsService",
            "$q",
            "$filter",
            "admin.documentmanagement.contactinfo.enumDetailLookup",
            "$confirm",
            "uiGridConstants",
        ];

        constructor(
            private contactService: CompanyContactService,
            private uiAlertsService: uic.UiAlertsService,
            private $q: ng.IQService,
            private $filter: ng.IFilterService,
            private enumDetailLookup: admin.documentManagement.recipients.IEnumDetailsProvider,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $confirm: IConfirmFactory,
            private uiGridConstants: uiGrid.IUiGridConstants,
        ) { }

        public getViewModel(): ICompanyContactListVM {
            const vm: ICompanyContactListVM = {
                isLoaded: true,
                spinnerStatus: {
                    active: false
                },
                columnDefs: [
                    {
                        field: "displayName",
                        displayName: "NAME",
                        visible: true,
                        cellTooltip: true,
                    },
                    {
                        field: "equityHolderCode",
                        displayName: "PARTICIPANT ID",
                        visible: true,
                    },
                    {
                        field: "jobTitle",
                        displayName: "TITLE",
                        visible: true,
                        filter: { type: "select" },
                        cellFilter: "lookupFilter",
                    },
                    {
                        field: "distributionGroups",
                        displayName: "Distribution Groups",
                        visible: true,
                        filter: { type: "select" },
                        cellFilter: "lookupsFilter",
                        cellTooltip: true,
                    },
                    {
                        field: "companyName",
                        displayName: "COMPANY NAME",
                        visible: false,
                    },
                    {
                        field: "email",
                        displayName: "EMAIL",
                        visible: true,
                        cellTooltip: true,
                    },
                    {
                        field: "phone",
                        displayName: "HOME CELL PHONE",
                        visible: true,
                    },
                    {
                        field: "isActive",
                        displayName: "ACTIVE",
                        visible: true,
                        type: "boolean",
                        filter: {
                            type: this.uiGridConstants.filter.SELECT,
                        },
                        cellFilter: "friendlyBoolFilter",
                    },
                    {
                        field: "authType",
                        displayName: "AUTHENTICATION",
                        visible: true,
                        filter: {
                            type: this.uiGridConstants.filter.SELECT,
                        },
                        cellFilter: "authTypeFilter",
                    }],
                selectedContacts: [],
                serverFilters: null,
            }

            vm.serverFilters = this.$q.all([
                this.contactService.getDistributionGroups(),
                this.contactService.getJobTitles()]
            ).then(p => {
                return [
                    {
                        id: "distributionGroups",
                        value: p[0].data.lookupValues.map(lv => lv.value)
                    },
                    {
                        id: "jobTitle",
                        value: p[1].data.lookupValues.map(lv => lv.value)
                    },
                    {
                        id: "isActive",
                        value: ["Yes", "No"]
                    },
                    {
                        id: "authType",
                        value: _.values(this.enumDetailLookup.AuthenticationLookup).map(a => a.description)
                    }
                ];
            });

            return vm;
        }

        public dataPager(pageSize: number, pageNum: number, filters: uic.types.IFilters, sort: uic.types.ISort) {

            if (filters) {
                const authTypeEnumFilter = this.$filter<Function>("authTypeEnumFilter");
                filters["authType"] = filters?.authType?.map(x => authTypeEnumFilter(x));
            }

            return this.contactService.getCompanyContacts(pageSize, pageNum, filters, sort);
        }
    }

    (() => {
        angular.module("settings.company.contacts")
            .service("settings.company.contacts.contactListControllerService", CompanyContactListControllerService);
    })();
}
