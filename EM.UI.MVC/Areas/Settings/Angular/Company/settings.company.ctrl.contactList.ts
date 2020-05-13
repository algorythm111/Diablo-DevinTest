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
                actionList: contacts.IListAction[]
            };
            actions: {
                dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort) => ng.IHttpPromise<contacts.ICompanyContactVM>,
                onClick: (contact: settings.company.dtos.ICompanyContactDto) => void;
                createContact: () => void;
            };

            constructor(private contactListControllerService: settings.company.contacts.ICompanyContactListControllerService,
                private uiAlertsService: any) {

                this.actions = {
                    createContact: this.createContact.bind(this),
                    dataPager: this.dataPager.bind(this),
                    onClick: this.onClick.bind(this)
                }

                this.vm = {
                    actionList: [
                        {
                            action: this.actions.createContact,
                            disabled: false,
                            displayName: "NEW CONTACT"
                        }
                    ]
                };

                this.listVm = this.contactListControllerService.getViewModel();
                this.uiAlertsService.clearAlerts();
            }

            private dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort) {
                return this.contactListControllerService.dataPager(pageSize, pageNum, asOfDat, filters, sort, this.listVm);
            }

            private onClick(contact: settings.company.dtos.ICompanyContactDto) {
                return this.contactListControllerService.onClick(contact);
            }

            private createContact() {
                return this.contactListControllerService.createContact();
            }
        }
    })()
}