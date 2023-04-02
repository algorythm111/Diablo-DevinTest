namespace settings.company.contacts {

    export class CompanyContactListControllerService {

        static readonly $inject = [
            "settings.company.contacts.contactService",
            "uiAlertsService",
            "$q",
            "$filter",
            "admin.documentmanagement.contactinfo.enumDetailLookup",
            "$uibModal",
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

        public deleteSelectedContacts(listVm: ICompanyContactListVM, refreshAfterDelCallback: () => void) {
            this.$confirm({ text: "Deleting company contact(s) cannot be undone. Continue?" }, { size: "sm" }).then(() => {
                if (listVm.selectedContacts.some(x => x.isLinkedToPackageEnvelope)) {
                    this.$uibModal.open({
                        templateUrl:
                            "/em/Areas/Settings/Angular/Company/Contacts/settings.company.contacts.modal.warningForDeleteContact.html",
                        controller: "settingsCompanyContactsValidationDeleteWarningCtrl",
                        controllerAs: "ctrl",
                        size: "sm"
                    });
                } else {
                    this.uiAlertsService.info("Deleting selected contact..");
                    const selectContactsCount = listVm.selectedContacts.length;
                    const promises = listVm.selectedContacts
                        .map(contact => this.contactService.deleteContact(contact.id));

                    this.$q.all(promises)
                        .then(results => {
                            let successfulCount = 0;
                            let warnings: string[] = [];
                            let index = 0;
                            results.forEach(result => {
                                if (result.successfulWithWarnings) {
                                    if (warnings.indexOf(result.warnings[0]) === -1) {
                                        warnings = warnings.concat(result.warnings[0]);
                                    }
                                    listVm.selectedContacts.splice(index, 1);
                                    index--;
                                } else if (result.successful) {
                                    successfulCount++;
                                }
                                index++;
                            });

                            if (successfulCount == selectContactsCount) {
                                this.uiAlertsService.success(`Successfully deleted ${successfulCount} company contact(s).`);
                            } else if (warnings.length > 0) {
                                this.uiAlertsService.danger("Error deleting some or all the contact(s). Please see the warnings below.");
                                warnings.forEach(warning => this.uiAlertsService.warning(warning));
                            } else {
                                this.uiAlertsService.danger("Error deleting company contact(s).");
                            }
                        }).catch(err => {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.createErrorAlert(err);
                        }).finally(() => {
                            refreshAfterDelCallback();
                        });
                }
            });
        }
    }

    (() => {
        angular.module("settings.company.contacts").service(
            "settings.company.contacts.contactListControllerService",
            CompanyContactListControllerService);
    })();
}
