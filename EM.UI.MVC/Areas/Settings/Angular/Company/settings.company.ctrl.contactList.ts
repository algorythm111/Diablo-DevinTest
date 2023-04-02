namespace settings.company {
    class CompanyContactListController implements ng.IController {
        public readonly listVm: contacts.ICompanyContactListVM = null;
        public readonly detailrelativeurl = "/em/Settings/Company/CompanyContactDetails/";
        public readonly actionList: uic.types.ICallbackAction[] = [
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
        ];

        private refreshAfterDelCallback: (idsShouldNotBeDeleted?: number[]) => void;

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
            (this.$scope as any).refreshAfterDelFn = this.refreshAfterDelFn.bind(this);
            (this.$scope as any).dataPager = this.dataPager.bind(this);
            this.listVm = this.contactListControllerService.getViewModel();
            this.uiAlertsService.clearAlerts();
        }

        private dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort) {
            return this.contactListControllerService.dataPager(pageSize, pageNum, asOfDat, filters, sort, this.listVm);
        }

        private createContact() {
            window.location.href = this.detailrelativeurl;
        }

        private refreshAfterDelFn(fn: () => void) {
            this.refreshAfterDelCallback = fn;
        }

        private deleteSelectedContacts() {
            if (!this.listVm.selectedContacts?.length) return;

            const idsToDelete = this.listVm.selectedContacts
                .filter(x => !x.isLinkedToPackageEnvelope)
                .map(x => x.id);

            const idsShouldNotBeDeleted = this.listVm.selectedContacts
                .filter(x => x.isLinkedToPackageEnvelope)
                .map(x => x.id)

            let confirmData: IConfirmFactoryData;

            if (!idsToDelete.length) {
                confirmData = {
                    text: `All selected contacts (${idsShouldNotBeDeleted.length}) are linked to a document package or envelope, and thus cannot be deleted. To disable the record, go to Contact Details page and deselect the Active checkbox.`,
                    ok: "OK",
                };
            } else if (idsShouldNotBeDeleted.length) {
                confirmData = {
                    text: `Some of selected contacts (${idsShouldNotBeDeleted.length}) are linked to a document package or envelope, and thus cannot be deleted. To disable the record, go to Contact Details page and deselect the Active checkbox.`,
                    ok: idsToDelete.length == 1 ? `Delete ${idsToDelete.length} contact` : `Delete ${idsToDelete.length} contacts`,
                }
            } else {
                confirmData = {
                    text: "Deleting contact(s) cannot be undone. Continue?",
                }
            }

            this.$confirm(confirmData, { size: 'sm' }).then(() => {
                const promises = idsToDelete.map(x => this.contactService.deleteContact(x));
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
                        this.refreshAfterDelCallback(idsShouldNotBeDeleted);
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
                });
            });
        }
    }

    (() => {
        angular.module("settings.company")
            .controller("settings.company.contactListController", CompanyContactListController);
    })()
}