namespace settings.company.contacts {
    (function () {
        angular.module("settings.company.contacts").service("settings.company.contacts.contactListControllerService", [
            "settings.company.contacts.contactService",
            "uiAlertsService",
            "$q",
            "$filter",
            "deleteService",
            "admin.documentmanagement.contactinfo.enumDetailLookup",
            "$uibModal",
            "$confirm",
            (contactService, uiAlertsService, $q, $filter, deleteService, enumDetailLookup, $uibModal, $confirm) => new CompanyContactListControllerService(contactService, uiAlertsService, $q, $filter, deleteService, enumDetailLookup, $uibModal, $confirm)]);

        class CompanyContactListControllerService implements ICompanyContactListControllerService {
            constructor(private contactService: ICompanyContactService,
                private uiAlertsService: uic.UiAlertsService,
                private $q: ng.IQService,
                private $filter: ng.IFilterService,
                private deleteService: util.interfaces.IDeleteService,
                private enumDetailLookup: admin.documentManagement.recipients.IEnumDetailsProvider,
                private $uibModal: ng.ui.bootstrap.IModalService,
                private $confirm: any) { }

            public getViewModel(): ICompanyContactListVM {
                let vm: ICompanyContactListVM = {
                    isLoaded: true,
                    spinnerStatus: {
                        active: false
                    },
                    columnDefs: [
                        { field: "displayName", displayName: "NAME", visible: true },
                        { field: "equityHolderCode", displayName: "PARTICIPANT ID", visible: true },
                        { field: "jobTitle.value", displayName: "TITLE", visible: true, filter: { type: "select" } },
                        { field: "distributionGroupsDisplay", displayName: "DISTRIBUTION GROUP", visible: true, filter: { type: "select" } },
                        { field: "companyName", displayName: "COMPANY NAME", visible: false },
                        { field: "email", displayName: "EMAIL", visible: true },
                        { field: "phone", displayName: "HOME CELL PHONE", visible: true },
                        { field: "activeVm", displayName: "ACTIVE", visible: true, type: "boolean", filter: { type: "select" } },
                        { field: "authTypeDetails.description", displayName: "DEFAULT AUTHENTICATION", visible: true, filter: { type: "select" } }],
                    selectedContacts: [],
                    serverFilters: null,
                    distributionGroupsPromise: this.contactService.getDistributionGroups(),
                    jobTitlePromise: this.contactService.getJobTitles()
                }

                vm.serverFilters = this.$q.all([vm.distributionGroupsPromise, vm.jobTitlePromise])
                    .then(p => {
                        return [
                            {
                                id: "distributionGroupsDisplay",
                                value: p[0].data.lookupValues.map(lv => lv.value)
                            },
                            {
                                id: "jobTitle.value",
                                value: p[1].data.lookupValues.map(lv => lv.value)
                            },
                            {
                                id: "activeVm",
                                value: ["Yes", "No"]
                            },
                            {
                                id: "authTypeDetails.description",
                                value: _.values(this.enumDetailLookup.AuthenticationLookup).map(a => a.description)
                            }
                        ];
                    });

                return vm;
            }

            public dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort, vm: ICompanyContactListVM) {
                this.uiAlertsService.clearAlerts();
                vm.spinnerStatus.active = true;
                let filter: settings.company.dtos.ICompanyContactFilter = filters === undefined || filters == null ? null :
                    {
                        displayName: filters["displayName"],
                        equityHolderCode: filters["equityHolderCode"],
                        jobTitle: filters["jobTitle.value"],
                        companyName: filters["companyName"],
                        email: filters["email"],
                        phone: filters["phone"],
                        distributionGroups: filters["distributionGroupsDisplay"],
                        active: filters["activeVm"],
                        authType: filters["authTypeDetails.description"]?.map(v => _.values(this.enumDetailLookup.AuthenticationLookup).find(a => a.description == v)?.enum)
                    }

                if (sort !== undefined && sort !== null) {
                    if (sort.sortColumn === "distributionGroupsDisplay") {
                        sort.sortColumn = "distributionGroups";
                    } else if (sort.sortColumn == "jobTitle.value") {
                        sort.sortColumn = "jobTitle";
                    } else if (sort.sortColumn == "lastModifiedDateVm") {
                        sort.sortColumn = "lastModifiedDate";
                    } else if (sort.sortColumn == "activeVm") {
                        sort.sortColumn = "active";
                    } else if (sort.sortColumn == "authTypeDetails.description") {
                        sort.sortColumn = "authType";
                    }
                }

                let promise = this.$q.all([vm.jobTitlePromise, vm.distributionGroupsPromise])
                    .then(p => {
                        return this.contactService.getContacts(pageSize, pageNum, filter, sort)
                            .then(res => {
                                res.data = res.data.map(d => this.mapContactToVM(d, p[1].data.lookupValues, p[0].data.lookupValues));
                                return res;
                            });
                    });

                promise.catch(() => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.addNewAlert({
                        type: "danger",
                        message: "Unable to retrieve contacts."
                    });
                });

                promise.finally(() => vm.spinnerStatus.active = false);

                return promise;
            }

            public mapContactToVM(contact: settings.company.dtos.ICompanyContactDto, distributionGroups: settings.utilities.lookups.services.ILookupValueDto[], jobTitles: settings.utilities.lookups.services.ILookupValueDto[]): ICompanyContactVM {
                var vm: ICompanyContactVM = {
                    active: contact.active,
                    activeVm: contact.active ? "Yes" : "No",
                    companyName: contact.companyName,
                    distributionGroupIds: contact.distributionGroupIds,
                    email: contact.email,
                    equityHolderId: contact.equityHolderId,
                    equityHolderCode: contact.equityHolderCode,
                    firstName: contact.firstName,
                    id: contact.id,
                    jobTitleId: contact.jobTitleId,
                    lastModifiedDate: contact.lastModifiedDate,
                    lastModifiedDateVm: new Date(contact.lastModifiedDate),
                    lastName: contact.lastName,
                    phone: contact.phone,
                    cellPhone: contact.cellPhone,
                    distributionGroups: this.$filter("orderBy")(contact.distributionGroupIds.map(dgi => distributionGroups.find(dg => dg.id === dgi)), dg => dg.value),
                    jobTitle: jobTitles.find(jt => jt.id == contact.jobTitleId),
                    distributionGroupsDisplay: null,
                    displayName: contact.lastName + ", " + contact.firstName,
                    authType: contact.authType,
                    authTypeDetails: this.enumDetailLookup.AuthenticationLookup[contact.authType],
                    isLinkedToPackageEnvelope: contact.isLinkedToPackageEnvelope
                }
                vm.distributionGroupsDisplay = vm.distributionGroups.map(dg => dg.value).join(", ");

                return vm;
            }

            public deleteSelectedContacts(listVm: ICompanyContactListVM, refreshAfterDelCallback: () => void) {
                let contactsLinkedToPackageEnvelope: number[] = [];
                this.$confirm({ text: 'Deleting contact(s) cannot be undone. Continue?' }, { size: 'sm' }).then(() => {

                    listVm.selectedContacts.forEach(contact => {
                        if (contact.isLinkedToPackageEnvelope === true) {
                            contactsLinkedToPackageEnvelope.push(contact.id);
                        }
                    });

                    if (contactsLinkedToPackageEnvelope.length > 0) {
                        this.$uibModal.open({
                            templateUrl:
                                '/em/Areas/Settings/Angular/Company/Contacts/settings.company.contacts.modal.warningForDeleteContact.html',
                            controller: 'settingsCompanyContactsValidationDeleteWarningCtrl',
                            controllerAs: 'ctrl',
                            size: 'sm'
                        });
                    } else {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({ type: "info", message: "Deleting selected contact.." });
                        let promises = [];
                        let selectContactsCount = listVm.selectedContacts.length;
                        listVm.selectedContacts.forEach(contact => {                            
                            promises.push(this.contactService.deleteContact(contact.id));
                        });

                        this.$q.all(promises)
                            .then(results => {
                                let successfulCount = 0;
                                let warnings:string[] = [];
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
                                    this.uiAlertsService.clearAlerts();
                                    this.uiAlertsService.addNewAlert({ type: "success", message: successfulCount + " Contact(s) deleted successfully" });

                                } else if (warnings.length > 0) {
                                    this.uiAlertsService.clearAlerts();
                                    this.uiAlertsService.addNewAlert({
                                        type: 'danger',
                                        message: 'Error deleting some or all the contact(s). Please see the warnings below.'
                                    });

                                    warnings.forEach(warning => {
                                        this.uiAlertsService.addNewAlert({
                                            type: 'warning',
                                            message: warning
                                        });
                                    });
                                } else {
                                    this.uiAlertsService.clearAlerts();
                                    this.uiAlertsService.addNewAlert({
                                        type: 'danger',
                                        message: 'Error deleting contact(s).'
                                    });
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
    })();
}
