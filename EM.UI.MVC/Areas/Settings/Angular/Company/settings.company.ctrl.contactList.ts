namespace settings.company {
    (function () {
        angular.module("settings.company").controller("settings.company.contactListController", [
            "settings.company.contacts.contactListControllerService",
            "uiAlertsService",
            "$scope",
            (contactListControllerService, uiAlertsService, $scope) => new CompanyContactListController(contactListControllerService, uiAlertsService, $scope)]);

        class CompanyContactListController implements ng.IController {
            listVm: contacts.ICompanyContactListVM = null;
            vm: {
                actionList: uic.types.ICallbackAction[];
                detailrelativeurl: string;
            };
            actions: {
                dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort) => ng.IHttpPromise<contacts.ICompanyContactVM>,
                createContact: () => void;
                deleteSelectedContacts: () => void;
                refreshAfterDelFn: (fn: () => void) => void;
            };
            refreshAfterDelCallback: () => void;

            constructor(
                private contactListControllerService: settings.company.contacts.CompanyContactListControllerService,
                private uiAlertsService: uic.UiAlertsService,
                $scope: ng.IScope
            ) {

                this.actions = {
                    createContact: this.createContact.bind(this),
                    dataPager: this.dataPager.bind(this),
                    deleteSelectedContacts: this.deleteSelectedContacts.bind(this),
                    refreshAfterDelFn: this.refreshAfterDelFn.bind(this),
                }

                this.vm = {
                    actionList: [
                        {
                            action: this.actions.createContact,
                            disabled: false,
                            displayName: "NEW CONTACT",
                            safeForReadOnly: false,
                        },
                        {
                            action: this.actions.deleteSelectedContacts,
                            disabled: false,
                            displayName: "DELETE SELECTED",
                            safeForReadOnly: false,
                        }
                    ],
                    detailrelativeurl: "/em/Settings/Company/CompanyContactDetails/"
                };

                $scope.$watch(() => this.listVm.selectedContacts, (n, o) => {
                    let delAction = this.vm.actionList[1];
                    if (this.listVm.selectedContacts === undefined || this.listVm.selectedContacts === null) {
                        delAction.disabled = true;
                    }
                    else if (this.listVm.selectedContacts.length === 0) {
                        delAction.disabled = true;
                    }
                    else {
                        delAction.disabled = false;
                    }
                });

                this.listVm = this.contactListControllerService.getViewModel();
                this.uiAlertsService.clearAlerts();
            }

            private dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort) {
                return this.contactListControllerService.dataPager(pageSize, pageNum, asOfDat, filters, sort, this.listVm);
            }

            private createContact() {
                window.location.href = this.vm.detailrelativeurl;
            }

            private refreshAfterDelFn(fn: () => void) {
                this.refreshAfterDelCallback = fn;
            }

            private deleteSelectedContacts() {
                this.contactListControllerService.deleteSelectedContacts(this.listVm, this.refreshAfterDelCallback)
            }
        }
    })()
}