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

        private dataPager(pageSize: number, pageNum: number, _: Date, filters: any, sort: uic.types.ISort) {
            return this.contactListControllerService.dataPager(pageSize, pageNum, filters, sort);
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
                    text: `All selected company contacts (${idsShouldNotBeDeleted.length}) are linked to a document package or envelope, and thus cannot be deleted. To disable the record, go to Contact Details page and deselect the Active checkbox.`,
                    ok: "OK",
                };
            } else if (idsShouldNotBeDeleted.length) {
                confirmData = {
                    text: `Some of selected company contacts (${idsShouldNotBeDeleted.length}) are linked to a document package or envelope, and thus cannot be deleted. To disable the record, go to Contact Details page and deselect the Active checkbox.`,
                    ok: idsToDelete.length == 1 ? `Delete ${idsToDelete.length} contact` : `Delete ${idsToDelete.length} contacts`,
                }
            } else {
                confirmData = {
                    text: "Deleting company contact(s) cannot be undone. Continue?",
                }
            }

            this.$confirm(confirmData, { size: 'sm' }).then(() => {
                if (!idsToDelete.length) return;

                this.uiAlertsService.info("Deleting contacts...");
                const promises = idsToDelete.map(x => this.contactService.deleteContact(x));
                this.$q.all(promises).then(saveResults => {
                    this.uiAlertsService.clearAlerts();

                    const deletedIds = saveResults.map(x => x.createdIds).reduce((acc, ids) => acc.concat(ids), []);
                    const notDeletedIds = idsToDelete.filter(x => deletedIds.indexOf(x) < 0);
                    idsShouldNotBeDeleted.push(...notDeletedIds);

                    // update the list to remove deleted items
                    this.refreshAfterDelCallback(idsShouldNotBeDeleted);

                    // show alerts
                    if (deletedIds.length) {
                        const successMessage = deletedIds.length === 1
                            ? `Successfully deleted ${deletedIds.length} company contact`
                            : `Successfully deleted ${deletedIds.length} company contacts`;
                        if (!idsShouldNotBeDeleted.length) {
                            this.uiAlertsService.success(successMessage + ".");
                        } else {
                            const warnMessage = idsShouldNotBeDeleted.length === 1
                                ? `, ${idsShouldNotBeDeleted.length} of selected records was not deleted.`
                                : `, ${idsShouldNotBeDeleted.length} of selected records were not deleted.`;
                            this.uiAlertsService.warning(successMessage + warnMessage);
                        }
                    } else {
                        const errorMessages = saveResults.map(x => x.errors).reduce((a, b) => a.concat(b), []);
                        if (errorMessages.length) {
                            errorMessages.forEach(x => this.uiAlertsService.danger(x));
                        } else {
                            this.uiAlertsService.danger("Error deleting company contact(s).");
                        }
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