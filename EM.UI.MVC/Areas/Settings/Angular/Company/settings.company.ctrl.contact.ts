namespace settings.company {
    (function () {
        angular.module("settings.company").controller("settingsCompanyContactsController", [
            "contactService",
            "uiAlertsService",
            "$q",
            "deleteService",
            (contactService, uiAlertsService, $q, deleteService) => new CompanyContactController(contactService, uiAlertsService, $q, deleteService)]);

        interface IListAction {
            displayName: string;
            action: () => void;
            disabled: boolean;
            safeForReadOnly?: boolean;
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

        interface ICompanyContactVM extends ICompanyContactDto {
            lastModifiedDateVm: Date;
            distributionGroups: ILookupValueDto[];
            jobTitle: ILookupValueDto;
            distributionGroupsDisplay: string;
            activeVm: string;
        }

        class CompanyContactController implements ng.IController, util.interfaces.IDeletableScope {
            spinnerStatus: {
                active: boolean
            };
            vm: {
                isLoaded: boolean;
                jobTitlePromise: angular.IPromise<angular.IHttpResponse<ILookupCategory>>;
                distributionGroupsPromise: angular.IPromise<angular.IHttpResponse<ILookupCategory>>;
                selectedContacts: ICompanyContactDto[];
                actionList: IListAction[];
                serverFilters: ng.IPromise<IServerFilter[]>;
                columnDefs: IColumnDefinition[];
                message: string;
                jobTitles: ILookupValueDto[];
                distributionGroups: ILookupValueDto[];
            };
            listReloadData: () => void = null;
            actions: {
                dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: ICompanyContactFilter, sort: ISort) => void;
                refreshAfterDelFn: (fn: () => void) => void;
                onClick: (contact: ICompanyContactDto) => void;
                deleteContact: (id: number) => ng.IHttpPromise<void>;
            }


            constructor(private contactService: ICompanyContactService,
                private uiAlertsService: any,
                private $q: ng.IQService,
                private deleteService: util.interfaces.IDeleteServiceInterface) {

                this.actions = {
                    dataPager: this.dataPager.bind(this),
                    onClick: this.onClick.bind(this),
                    refreshAfterDelFn: this.refreshAfterDelFn.bind(this),
                    deleteContact: this.deleteContact.bind(this)
                }

                this.spinnerStatus = {
                    active: false
                };
                this.vm = {
                    selectedContacts: [],
                    isLoaded: true,
                    actionList: [
                        {
                            action: this.createContact.bind(this),
                            disabled: false,
                            displayName: "NEW CONTACT"
                        },
                        {
                            action: this.deleteSelectedContacts.bind(this),
                            disabled: false,
                            displayName: "DELETE SELECTED",
                            safeForReadOnly: false
                        }
                    ],
                    columnDefs: [
                        { field: "displayName", displayName: "NAME", visible: true },
                        { field: "equityHolderCode", displayName: "PARTICIPANT ID", visible: true },
                        { field: "jobTitle.value", displayName: "TITLE", visible: true, filter: { type: "select" } },
                        { field: "distributionGroupsDisplay", displayName: "DISTRIBUTION GROUP", visible: true, filter: { type: "select" } },
                        { field: "companyName", displayName: "COMPANY NAME", visible: false },
                        { field: "email", displayName: "EMAIL", visible: true },
                        { field: "phone", displayName: "MOBILE PHONE", visible: true },
                        { field: "activeVm", displayName: "IS ACTIVE", visible: true, type: "boolean", filter: { type: "select" } }
                    ],
                    message: null,
                    jobTitlePromise: contactService.getJobTitles(),
                    distributionGroupsPromise: contactService.getDistributionGroups(),
                    distributionGroups: [],
                    jobTitles: [],
                    serverFilters: null
                };

                this.vm.jobTitlePromise.then(results => this.vm.jobTitles = results.data.lookupValues);
                this.vm.distributionGroupsPromise.then(results => this.vm.distributionGroups = results.data.lookupValues);

                this.vm.serverFilters = $q.all([this.vm.distributionGroupsPromise, this.vm.jobTitlePromise])
                    .then(promises => {
                        return [
                            {
                                id: "distributionGroupsDisplay",
                                value: promises[0].data.lookupValues.map(lv => lv.value)
                            },
                            {
                                id: "jobTitle.value",
                                value: promises[1].data.lookupValues.map(lv => lv.value)
                            },
                            {
                                id: "activeVm",
                                value: ["Yes", "No"]
                            }
                        ]
                    });

                this.uiAlertsService.clearAlerts();
            }

            public dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: ISort) {
                this.uiAlertsService.clearAlerts();
                let filter: ICompanyContactFilter = filters === undefined || filters == null ? null :
                    {
                        displayName: filters["displayName"],
                        equityHolderCode: filters["equityHolderCode"],
                        jobTitle: filters["jobTitle.value"],
                        companyName: filters["companyName"],
                        email: filters["email"],
                        phone: filters["phone"],
                        distributionGroups: filters["distributionGroupsDisplay"],
                        active: filters["activeVm"]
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
                    }
                }

                let promise = this.$q.all([this.vm.jobTitlePromise, this.vm.distributionGroupsPromise])
                    .then(() => {
                        return this.contactService.getContacts(pageSize, pageNum, filter, sort)
                            .then(res => {
                                res.data = res.data.map(d => this.mapContactToVM(d, this.vm.distributionGroups, this.vm.jobTitles));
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

                return promise;
            }

            public onClick(contact: ICompanyContactDto) {
                alert(contact); // Row in table was clicked
            }

            private createContact() {
                window.location.href = '/em/Settings/Company/CompanyContactDetails';
            }

            public reloadData() {
                if (this.listReloadData !== null) {
                    this.listReloadData();
                }
            }

            private deleteSelectedContacts() {
                this.deleteService.confirmAndDelete(
                    "Deleting contacts cannot be undone. Continue?",
                    "sm",
                    this.vm.selectedContacts,
                    "contacts",
                    this,
                    this.spinnerStatus.active,
                    this.uiAlertsService,
                    this.actions.deleteContact);
            }

            private deleteContact(id: number): ng.IHttpPromise<void> {
                return this.contactService.deleteContact(id);
            }

            public refreshAfterDelFn(fn: () => void) {
                this.listReloadData = fn;
            }

            private mapContactToVM(contact: ICompanyContactDto, distributionGroups: ILookupValueDto[], jobTitles: ILookupValueDto[]): ICompanyContactVM {
                var vm: ICompanyContactVM = {
                    active: contact.active,
                    activeVm: contact.active ? "Yes" : "No",
                    companyName: contact.companyName,
                    displayName: contact.displayName,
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
                    distributionGroups: contact.distributionGroupIds.map(dgi => distributionGroups.find(dg => dg.id === dgi)),
                    jobTitle: jobTitles.find(jt => jt.id == contact.jobTitleId),
                    distributionGroupsDisplay: null
                }
                vm.distributionGroupsDisplay = vm.distributionGroups.map(dg => dg.value).join(", ");

                return vm;
            }
        }
    })();
}
