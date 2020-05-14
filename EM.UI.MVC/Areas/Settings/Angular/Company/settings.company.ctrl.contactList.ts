namespace settings.company {
    (function () {
        angular.module("settings.company").controller("settings.company.contactListController", [
            "settings.company.contacts.contactListControllerService",
            "uiAlertsService",
            "$q",
            (contactListControllerService, uiAlertsService, $q) => new CompanyContactListController(contactListControllerService, uiAlertsService)]);

        class CompanyContactListController implements ng.IController {
            listVm: contacts.ICompanyContactListVM = null;
            vm: {
                actionList: contacts.ICallbackAction[];
                detailrelativeurl: string;
            };
            actions: {
                dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort) => ng.IHttpPromise<contacts.ICompanyContactVM>,
                createContact: () => void;
            };

            constructor(private contactListControllerService: settings.company.contacts.ICompanyContactListControllerService,
                private uiAlertsService: any) {

                this.actions = {
                    createContact: this.createContact.bind(this),
                    dataPager: this.dataPager.bind(this),
                }

                this.vm = {
                    actionList: [
                        {
                            action: this.actions.createContact,
                            disabled: false,
                            displayName: "NEW CONTACT"
                        }
                    ],
                    detailrelativeurl: "/em/Settings/Company/CompanyContactDetails/"
                };

                this.listVm = this.contactListControllerService.getViewModel();
                this.uiAlertsService.clearAlerts();
            }

            private dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort) {
                return this.contactListControllerService.dataPager(pageSize, pageNum, asOfDat, filters, sort, this.listVm);
            }

            private createContact() {
                window.location.href = this.vm.detailrelativeurl;
            }
        }
    })()
}