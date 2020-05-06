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

        interface ICompanyContactControllerScope extends ng.IScope {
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
                    { field: "displayName", displayName: "Name", visible: true },
                    { field: "equityHolderId", displayName: "Participant Id", visible: true },
                    { field: "jobTitle", displayName: "Title", visible: true },
                    { field: "distributionGroups", displayName: "Distribution Group", visible: true, filter: { type: "select" } },
                    { field: "email", displayName: "Email", visible: true },
                    { field: "phone", displayName: "Phone", visible: true },
                    { field: "lastModifiedDate", displayName: "Last Modified Date", visible: true, type: 'date', cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
                ];

                $scope.message = null;

                this.jobTitlePromise = contactService.getJobTitles();
                this.jobTitlePromise.then(results => this.$scope.jobTitles = results.data.lookupValues);

                this.distributionGroupsPromise = contactService.getDistributionGroups();
                this.distributionGroupsPromise.then(results => this.$scope.distributionGroups = results.data.lookupValues);

                $scope.serverFilters = this.distributionGroupsPromise
                    .then(results => {
                        let distGroups = results.data.lookupValues;
                        let filterOptions = [{ id: "distributionGroups", value: distGroups }];
                        this.$scope.distributionGroups = distGroups;
                        return filterOptions;
                    });

                this.uiAlertsService.clearAlerts();
            }

            private dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: Map<string, string[]>, sort: string[]) {
                this.uiAlertsService.clearAlerts();
                let promise = this.$q.all(jobTitlePromise, distributionGroupsPromise)

                this.contactService.getContacts(pageSize, pageNum, filters, sort)
                    .then(res => res.data.map(d => {
                        d.jobTitle = this.$scope.jobTitles.filter(jt => jt.id == d.jobTitleId)[0];
                        d.distributionGroups = this.$scope.distributionGroups.filter(dg => d.distributionGroupIds.indexOf(dg.id) >= 0);
                        return d;
                    }));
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
        }
    })();
}
