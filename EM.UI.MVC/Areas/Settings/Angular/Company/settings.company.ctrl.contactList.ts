namespace settings.company {
    class CompanyContactListController implements ng.IController {
        listVm: contacts.ICompanyContactListVM = null;
        vm: {
            actionList: uic.types.ICallbackAction[];
            detailrelativeurl: string;
        };
        actions: {
            dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort) => ng.IHttpPromise<contacts.ICompanyContactVM>,
            refreshAfterDelFn: (fn: () => void) => void;
        };
        refreshAfterDelCallback: () => void;

        static readonly $inject = [
            "settings.company.contacts.contactListControllerService",
            "uiAlertsService",
            "$scope",
            "$confirm",
            "settings.company.contacts.contactService",
            "$q",
        ];

        constructor(
            private readonly contactListControllerService: settings.company.contacts.CompanyContactListControllerService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $scope: ng.IScope,
            private readonly $confirm: IConfirmFactory,
            private readonly contactService: settings.company.contacts.CompanyContactService,
            private readonly $q: ng.IQService,
        ) {

            this.actions = {
                dataPager: this.dataPager.bind(this),
                refreshAfterDelFn: this.refreshAfterDelFn.bind(this),
            }

            this.vm = {
                actionList: [
                    {
                        action: this.createContact.bind(this),
                        disabled: false,
                        displayName: "NEW CONTACT",
                        safeForReadOnly: false,
                    },
                    {
                        action: this.deleteSelectedContacts.bind(this),
                        disabled: () => !this.listVm.selectedContacts?.length,
                        displayName: "DELETE SELECTED",
                        safeForReadOnly: false,
                    }
                ],
                detailrelativeurl: "/em/Settings/Company/CompanyContactDetails/"
            };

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
            let message = "Deleting contact(s) cannot be undone. Continue?";
            let okText = "Delete";

            if (this.listVm.selectedContacts.some(x => x.isLinkedToPackageEnvelope)) {
                message = "Some of selected contacts are linked to a document package or envelope, and thus cannot be deleted. Deselect the Active flag to disable the record.";
                okText = "Delete eligible contacts only";
            }

            this.$confirm({ text: message, ok: okText }, { size: 'sm' }).then(() => {
                const promises = this.listVm.selectedContacts
                    .filter(x => !x.isLinkedToPackageEnvelope)
                    .map(x => this.contactService.deleteContact(x.id));

                if (!promises.length) return;

                this.uiAlertsService.info("Deleting contacts...");
                this.$q.all(promises).then(results => {
                    let successfulCount = 0;
                    let warnings: string[] = [];
                    let index = 0;
                    results.forEach(result => {
                        if (result.successfulWithWarnings) {
                            if (warnings.indexOf(result.warnings[0]) === -1) {
                                warnings = warnings.concat(result.warnings[0]);
                            }
                            this.listVm.selectedContacts.splice(index, 1);
                            index--;
                        } else if (result.successful) {
                            successfulCount++;
                        }
                        index++;
                    });

                    if (successfulCount == promises.length) {
                        this.uiAlertsService.success(`Successfully deleted ${successfulCount} contact(s)`);
                    } else if (warnings.length > 0) {
                        this.uiAlertsService.danger("Error deleting some or all the contact(s). Please see the warnings below.");

                        warnings.forEach(warning => {
                            this.uiAlertsService.warning(warning);
                        });
                    } else {
                        this.uiAlertsService.danger("Error deleting contact(s).");
                    }
                }).catch(err => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                }).finally(() => {
                    this.refreshAfterDelCallback();
                });
            });
        }
    }

    (function () {
        angular.module("settings.company")
            .controller("settings.company.contactListController", CompanyContactListController);
    })()
}