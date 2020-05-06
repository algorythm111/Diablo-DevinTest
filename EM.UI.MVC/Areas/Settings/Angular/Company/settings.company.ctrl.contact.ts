namespace settings.company {
    (function () {
        angular.module("settings.company").controller("settingsCompanyContactsController", [
            "contactService",
            "$scope",
            "uiAlertsService",
            (contactService, $scope, uiAlertsService) => new CompanyContactController(contactService, $scope, uiAlertsService)]);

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
        }

        class CompanyContactController implements ng.IController {
            constructor(private contactService: ICompanyContactService,
                $scope: ICompanyContactControllerScope,
                private uiAlertsService: any) {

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
                    { field: "name", displayName: "Name", visible: true },
                    { field: "participantId", displayName: "Participant Id", visible: true },
                    { field: "title", displayName: "Title", visible: true },
                    { field: "distributionGroups", displayName: "Distribution Group", visible: true, filter: { type: "select" } },
                    { field: "email", displayName: "Email", visible: true },
                    { field: "phone", displayName: "Phone", visible: true },
                    { field: "lastModifiedDate", displayName: "Last Modified Date", visible: true, type: 'date', cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
                ];

                $scope.message = null;
                $scope.serverFilters = contactService.getDistributionGroups()
                    .then(results => {
                        let distGroups = results.data.lookupValues;
                        let filterOptions = [{ id: "distributionGroups", value: distGroups }];
                        return filterOptions;
                    });

                this.uiAlertsService.clearAlerts();
            }

            private dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: Map<string, string[]>, sort: string[]) {
                this.uiAlertsService.clearAlerts();
                let promise = this.contactService.getContacts(pageSize, pageNum, filters, sort);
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
