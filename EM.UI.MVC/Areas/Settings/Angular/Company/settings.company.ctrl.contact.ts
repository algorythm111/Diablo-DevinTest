namespace settings.company {
    (function () {
        angular.module("settings.company").controller("settingsCompanyContactsController", [
            "contactService",
            "$scope",
            "uiAlertsService",
            "$q",
            (contactService, $scope, uiAlertsService, $q) => new CompanyContactController(contactService, $scope, uiAlertsService, $q)]);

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

        interface ICompanyContactVM extends ICompanyContactDto {
            lastModifiedDateVm: Date;
            distributionGroups: ILookupValueDto[];
            jobTitle: ILookupValueDto;
            distributionGroupsDisplay: string;
        }

        interface ICompanyContactControllerScope extends ng.IScope {
            distributionGroupsPromise: angular.IPromise<angular.IHttpResponse<ILookupCategory>>;
            jobTitlePromise: angular.IPromise<angular.IHttpResponse<ILookupCategory>>;
            isLoaded: boolean;
            spinnerStatus: {
                active: boolean
            };
            selectedContacts: ICompanyContactDto[];
            actionList: IListAction[];
            dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: Map<string, string[]>, sort: string[]): void;
            onClick(contact: ICompanyContactDto): void;
            createContact(): void;
            serverFilters: ng.IPromise<IServerFilter[]>;
            columnDefs: IColumnDefinition[];
            message: string;
            jobTitles: ILookupValueDto[];
            distributionGroups: ILookupValueDto[];
        }

        class CompanyContactController implements ng.IController {
            constructor(private contactService: ICompanyContactService,
                private $scope: ICompanyContactControllerScope,
                private uiAlertsService: any,
                private $q: ng.IQService) {

                $scope.dataPager = this.dataPager.bind(this);
                $scope.onClick = this.onClick.bind(this);
                $scope.createContact = this.createContact.bind(this);

                $scope.isLoaded = true;
                $scope.spinnerStatus = {
                    active: false
                }
                $scope.selectedContacts = [];
                $scope.actionList = [
                    {
                        action: $scope.createContact,
                        disabled: false,
                        displayName: "NEW CONTACT"
                    }
                ];

                $scope.columnDefs = [
                    { field: "displayName", displayName: "NAME", visible: true },
                    { field: "equityHolderCode", displayName: "PARTICIPANT ID", visible: true },
                    { field: "jobTitle.value", displayName: "TITLE", visible: true, filter: { type: "select" } },
                    { field: "distributionGroupsDisplay", displayName: "DISTRIBUTION GROUP", visible: true, filter: { type: "select" } },
                    { field: "companyName", displayName: "COMPANY NAME", visible: false },
                    { field: "email", displayName: "EMAIL", visible: true },
                    { field: "phone", displayName: "MOBILE PHONE", visible: true },
                    { field: "lastModifiedDateVm", displayName: "LAST MODIFIED DATE", visible: true, type: 'date', cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
                ];

                $scope.message = null;

                $scope.jobTitlePromise = contactService.getJobTitles();
                $scope.jobTitlePromise.then(results => this.$scope.jobTitles = results.data.lookupValues);

                $scope.distributionGroupsPromise = contactService.getDistributionGroups();
                $scope.distributionGroupsPromise.then(results => this.$scope.distributionGroups = results.data.lookupValues);

                $scope.serverFilters = $q.all([$scope.distributionGroupsPromise, $scope.jobTitlePromise])
                    .then(promises => {
                        return [
                            {
                                id: "distributionGroupsDisplay",
                                value: promises[0].data.lookupValues.map(lv => lv.value)
                            },
                            {
                                id: "jobTitle.value",
                                value: promises[1].data.lookupValues.map(lv => lv.value)
                            }
                        ]
                    });

                this.uiAlertsService.clearAlerts();
            }

            private dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: ISort) {
                this.uiAlertsService.clearAlerts();
                var filterModel: any = {};
                var sortModel = {};
                if (filters !== undefined && filters !== null) {
                    Object.keys(filters).forEach(k => {
                        if (k === "distributionGroupsDisplay") {
                            filterModel["distributionGroups"] = filters[k];
                        } else if (k == "jobTitle.value") {
                            filterModel["jobTitle"] = filters[k];
                        } else if (k == "lastModifiedDateVm") {
                            filterModel["lastModifiedDate"] = filters[k];
                        } else {
                            filterModel[k] = filters[k];
                        }
                    });
                }
                if (sort !== undefined && sort !== null) {
                    if (sort.sortColumn === "distributionGroupsDisplay") {
                        sort.sortColumn = "distributionGroups";
                    } else if (sort.sortColumn == "jobTitle.value") {
                        sort.sortColumn = "jobTitle";
                    } else if (sort.sortColumn == "lastModifiedDateVm") {
                        sort.sortColumn = "lastModifiedDate";
                    }
                }

                let promise = this.$q.all([this.$scope.jobTitlePromise, this.$scope.distributionGroupsPromise])
                    .then(() => {
                        return this.contactService.getContacts(pageSize, pageNum, filterModel, sort)
                            .then(res => {
                                res.data = res.data.map(d => this.mapContactToVM(d, this.$scope.distributionGroups, this.$scope.jobTitles));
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

            private onClick(contact: ICompanyContactDto) {
                alert(contact); // Row in table was clicked
            }

            private createContact() {
                window.location.href = '/em/Settings/Company/CompanyContactDetails';
            }

            private mapContactToVM(contact: ICompanyContactDto, distributionGroups: ILookupValueDto[], jobTitles: ILookupValueDto[]): ICompanyContactVM {
                var vm: ICompanyContactVM = {
                    active: contact.active,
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
