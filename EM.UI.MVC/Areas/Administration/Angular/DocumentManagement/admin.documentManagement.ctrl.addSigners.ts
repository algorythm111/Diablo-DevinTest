namespace admin.documentManagement {
    (() => {
        class DocumentManagementAddSignersController implements ng.IController {
            public contactsActionList: uic.types.ICallbackAction[] = [
                {
                    displayName: "ADD SELECTED",
                    action: this.addSelectedCompanyContacts.bind(this),
                    disabled: () => !this.listVm?.selectedContacts?.length
                        || this.listVm?.selectedContacts?.length > this.maxCount
                }
            ];

            public distributionGroupsActionList: uic.types.ICallbackAction[] = [
                {
                    displayName: "ADD SELECTED",
                    action: this.addDistributionGroup.bind(this),
                    disabled: () => !this.selectedDistributionGroups?.length,
                }
            ];

            public newContactActionList: uic.types.ICallbackAction[] = [
                {
                    displayName: "SAVE AND ADD",
                    action: this.saveContact.bind(this),
                    disabled: () => this.contactSaving?.value,
                    safeForReadOnly: false,
                }
            ];

            public distributionGroupsColumnDefs: uiGrid.IColumnDef[] = [
                {
                    displayName: "Name",
                    field: "value",
                    visible: true,
                },
                {
                    displayName: "Description",
                    field: "description",
                    visible: true,
                },
            ];

            public listVm: settings.company.contacts.ICompanyContactListVM;
            public contact = {
                isActive: true,
                authType: admin.documentManagement.recipients.AuthenticationType.EmailTwoFactor,
            } as settings.company.contacts.ICompanyContact;
            public contactForm: IFormController;
            public signerSource = recipients.SignerSource.EquityHolder;
            public readonly contactSaving: uic.types.IBindable<boolean> = { value: false };
            public readonly selectedEquityholders: any[];
            public readonly selectedDistributionGroups: any[];

            public readonly excludedEquityHolderIds = this.getExcludedIds(recipients.SignerSource.EquityHolder);
            private readonly excludedCompanyContactIds = this.getExcludedIds(recipients.SignerSource.CompanyContact);

            public static readonly $inject = [
                "maxCount",
                "packageOptions",
                "packageType",
                "packageRecipients",
                "$uibModalInstance",
                "settings.company.contacts.contactListControllerService",
                "settings.company.contacts.contactService",
                "uiAlertsService",
                "$scope",
                "validationService",
            ];

            constructor(
                public readonly maxCount: number, // used in html
                public readonly packageOptions: PackageOptions[], // used in html
                private readonly packageType: documentPackages.PackageType,
                private readonly packageRecipients: recipients.ISigner[],
                private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
                private readonly contactListControllerService: settings.company.contacts.CompanyContactListControllerService,
                private readonly contactService: settings.company.contacts.CompanyContactService,
                private readonly uiAlertsService: uic.UiAlertsService,
                private readonly $scope: ng.IScope,
                private readonly validationService: ValidationService,
            ) {
                (this.$scope as any).contactListDataPager = this.contactListDataPager.bind(this);
                (this.$scope as any).addSelectedEquityholders = this.addSelectedEquityholders.bind(this);
                (this.$scope as any).contactFormFn = this.contactFormCallback.bind(this);
                (this.$scope as any).distributionGroupsDataSource = this.contactService.getDistributionGroups();

                this.listVm = this.contactListControllerService.getViewModel();
            }

            public get isAddDistributionGroupRadioVisible() {
                return this.packageType === documentPackages.PackageType.Signature;
            }

            public onSignerSourceChange() {
                this.selectedEquityholders?.splice(0, this.selectedEquityholders.length);
                this.selectedDistributionGroups?.splice(0, this.selectedDistributionGroups.length);

                this.listVm?.selectedContacts?.splice(0, this.listVm?.selectedContacts.length);
            }

            public closeModal(result?: IAddSignerResult) {
                this.$uibModalInstance.close(result);
            }

            private getExcludedIds(signerType: recipients.SignerSource) {
                return (this.packageRecipients || [])
                    .filter(x => x.type === signerType)
                    .map(x => x.entityId);
            }

            private addSelectedEquityholders() {
                this.closeModal({
                    source: this.signerSource,
                    participantSigners: this.selectedEquityholders,
                });
            }

            private addSelectedCompanyContacts() {
                this.closeModal({
                    source: this.signerSource,
                    contactSigners: this.listVm.selectedContacts,
                });
            }

            private addDistributionGroup() {
                this.closeModal({
                    source: this.signerSource,
                    distributionGroup: this.selectedDistributionGroups[0],
                });
            }

            private contactListDataPager(pageSize: number, pageNum: number, _: Date, filters: any, sort: uic.types.ISort) {
                return this.contactListControllerService.dataPager(pageSize, pageNum, filters, sort)
                    .then(x => {
                        x.data?.forEach(item => {
                            if (this.excludedCompanyContactIds.indexOf(item.id) > -1) {
                                item.isCheckboxRemoved = true;
                            }
                        });
                        return x;
                    });
            }

            private contactFormCallback(form: ng.IFormController) {
                this.contactForm = form;
            }

            saveContact() {
                this.validationService.setFormDirty(this.contactForm);
                if (this.contactForm.$invalid) {
                    return;
                }

                this.contactSaving.value = true;
                this.contactService.createContact(this.contact)
                    .finally(() => this.contactSaving.value = false)
                    .then(result => {
                        if (!result.successful) throw result;
                        const id = result.createdIds[0];
                        if (!id) throw result;
                        this.contact.id = id;
                        this.closeModal({
                            source: this.signerSource,
                            newContact: this.contact
                        });
                    }).catch(err => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    });
            }
        }

        angular.module('admin.documentManagement')
            .controller('adminDocMgmtAddSignersController', DocumentManagementAddSignersController);
    })();
}