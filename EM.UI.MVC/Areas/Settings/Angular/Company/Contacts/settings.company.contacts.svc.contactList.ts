namespace settings.company.contacts {
    (function () {
        angular.module("settings.company.contacts").service("settings.company.contacts.contactListControllerService", [
            "settings.company.contacts.contactService",
            "uiAlertsService",
            "$q",
            (contactService, uiAlertsService, $q) => new CompanyContactListControllerService(contactService, uiAlertsService, $q)]);

        class CompanyContactListControllerService implements ICompanyContactListControllerService {
            constructor(private contactService: ICompanyContactService,
                private uiAlertsService: any,
                private $q: ng.IQService) {
             
            }

            public configure($scope: ICompanyContactControllerScope) {
                $scope.isLoaded = true;
                $scope.spinnerStatus = {
                    active: false
                }
                $scope.selectedContacts = [];

                $scope.columnDefs = [
                    { field: "displayName", displayName: "NAME", visible: true },
                    { field: "equityHolderCode", displayName: "PARTICIPANT ID", visible: true },
                    { field: "jobTitle.value", displayName: "TITLE", visible: true, filter: { type: "select" } },
                    { field: "distributionGroupsDisplay", displayName: "DISTRIBUTION GROUP", visible: true, filter: { type: "select" } },
                    { field: "companyName", displayName: "COMPANY NAME", visible: false },
                    { field: "email", displayName: "EMAIL", visible: true },
                    { field: "phone", displayName: "MOBILE PHONE", visible: true },
                    { field: "activeVm", displayName: "IS ACTIVE", visible: true, type: "boolean", filter: { type: "select" } }
                ];

                $scope.message = null;

                $scope.jobTitlePromise = this.contactService.getJobTitles();
                $scope.jobTitlePromise.then(results => $scope.jobTitles = results.data.lookupValues);

                $scope.distributionGroupsPromise = this.contactService.getDistributionGroups();
                $scope.distributionGroupsPromise.then(results => $scope.distributionGroups = results.data.lookupValues);

                $scope.serverFilters = this.$q.all([$scope.distributionGroupsPromise, $scope.jobTitlePromise])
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

            public dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: setttingscompanydtos.ISort, $scope: ICompanyContactControllerScope) {
                this.uiAlertsService.clearAlerts();
                let filter: settings.company.dtos.ICompanyContactFilter = filters === undefined || filters == null ? null :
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

                let promise = this.$q.all([$scope.jobTitlePromise, $scope.distributionGroupsPromise])
                    .then(() => {
                        return this.contactService.getContacts(pageSize, pageNum, filter, sort)
                            .then(res => {
                                res.data = res.data.map(d => this.mapContactToVM(d, $scope.distributionGroups, $scope.jobTitles));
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

            public onClick(contact: setttingscompanydtos.ICompanyContactDto) {
                alert(contact); // Row in table was clicked
            }

            public createContact() {
                window.location.href = '/em/Settings/Company/CompanyContactDetails';
            }

            public mapContactToVM(contact: setttingscompanydtos.ICompanyContactDto, distributionGroups: setttingscompanydtos.ILookupValueDto[], jobTitles: setttingscompanydtos.ILookupValueDto[]): ICompanyContactVM {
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
