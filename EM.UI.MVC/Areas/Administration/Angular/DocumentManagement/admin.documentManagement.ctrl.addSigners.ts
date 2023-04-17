namespace admin.documentManagement {
    (() => {
        class DocumentManagementAddSignersController implements ng.IController {
            listVm: settings.company.contacts.ICompanyContactListVM = null;
            vm: {
                contactListActionList: uic.types.ICallbackAction[],
                newContactActionList: uic.types.ICallbackAction[],
                addSignerSource: recipients.SignerSource,
                participantSelectedRows: [],
                distributionGroups: settings.utilities.lookups.services.ILookupValueDto[],
                selectedDistributionGroup: settings.utilities.lookups.services.ILookupValueDto,
                loading: boolean,
                contactForm: ng.IFormController,
                contactSaving: uic.types.IBindable<boolean>,
                maxCount: number,
            };
            detailsVm: settings.company.contacts.IContactDetailVM;
            actions: {
                dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort) => ng.IHttpPromise<settings.company.contacts.ICompanyContactVM>,
                addSelectedCompanyContacts: () => void,
                onSignerSourceSelectionChange: () => void,
                addSelectedEquityholders: () => void,
                closeModal: () => void,
                addDistributionGroup: () => void,
                onDistributionGroupSelect: (distributionGroup: settings.utilities.lookups.services.ILookupValueDto) => void,
                contactFormFn: (form: ng.IFormController) => void;
            };

            public readonly excludedEquityHolderIds = this.getExcludedIds(recipients.SignerSource.EquityHolder);
            private readonly excludedCompanyContactIds = this.getExcludedIds(recipients.SignerSource.CompanyContact);

            public static readonly $inject = [
                "$uibModalInstance",
                "settings.company.contacts.contactListControllerService",
                "settings.company.contacts.contactDetailControllerService",
                "uiAlertsService",
                "packageType",
                'maxCount',
                'packageRecipients',
            ];

            constructor(
                private $uibModalInstance: any,
                private contactListControllerService: settings.company.contacts.CompanyContactListControllerService,
                private contactDetailControllerService: settings.company.contacts.ContactDetailControllerService,
                private uiAlertsService: uic.UiAlertsService,
                public packageType: string, // 'packageType' is used in the template
                public maxCount: number,
                readonly packageRecipients: recipients.ISigner[],
            ) {
                this.actions = {
                    dataPager: this.dataPager.bind(this),
                    addSelectedCompanyContacts: this.addSelectedCompanyContacts.bind(this),
                    onSignerSourceSelectionChange: this.onSignerSourceSelectionChange.bind(this),
                    addSelectedEquityholders: this.addSelectedEquityholders.bind(this),
                    closeModal: this.closeModal.bind(this),
                    addDistributionGroup: this.addDistributionGroup.bind(this),
                    onDistributionGroupSelect: this.onDistributionGroupSelect.bind(this),
                    contactFormFn: this.contactFormCallback.bind(this)
                }

                this.vm = {
                    contactListActionList: [
                        {
                            displayName: "ADD SELECTED",
                            action: this.actions.addSelectedCompanyContacts,
                            disabled: () => !this.listVm.selectedContacts?.length || this.listVm.selectedContacts?.length > this.maxCount
                        }
                    ],
                    newContactActionList: [
                        {
                            displayName: "SAVE AND ADD",
                            action: this.saveContact.bind(this),
                            disabled: () => this.vm.contactSaving?.value,
                            safeForReadOnly: false,
                        }
                    ],
                    addSignerSource: admin.documentManagement.recipients.SignerSource.EquityHolder,
                    participantSelectedRows: [],
                    distributionGroups: [],
                    selectedDistributionGroup: null,
                    loading: true,
                    contactForm: null,
                    contactSaving: { value: false },
                    maxCount: this.maxCount
                };

                this.listVm = this.contactListControllerService.getViewModel();

                this.contactDetailControllerService.getContactDetailVM()
                    .then(detailVm => {
                        this.detailsVm = detailVm;
                    });

            }

            public get isAddDistributionGroupDisabled() {
                return !this.vm.selectedDistributionGroup;
            }

            private onSignerSourceSelectionChange(value) {
                this.vm.participantSelectedRows = [];
            }

            private getExcludedIds(signerType: recipients.SignerSource) {
                return (this.packageRecipients || [])
                    .filter(x => x.type === signerType)
                    .map(x => x.entityId);
            }

            private addSelectedEquityholders() {
                const recipients: IAddSignerResult = {
                    source: this.vm.addSignerSource,
                    participantSigners: this.vm.participantSelectedRows,
                    contactSigners: null,
                    distributionGroup: null,
                    newContact: null
                };
                this.$uibModalInstance.close(recipients);
            };

            private addSelectedCompanyContacts() {
                const recipients: IAddSignerResult = {
                    source: this.vm.addSignerSource,
                    participantSigners: null,
                    contactSigners: this.listVm.selectedContacts,
                    distributionGroup: null,
                    newContact: null
                };
                this.$uibModalInstance.close(recipients);
            };

            private addDistributionGroup() {
                const recipients: IAddSignerResult = {
                    source: this.vm.addSignerSource,
                    participantSigners: null,
                    contactSigners: null,
                    distributionGroup: this.vm.selectedDistributionGroup,
                    newContact: null
                };
                this.$uibModalInstance.close(recipients);
            }

            private closeModal() {
                this.$uibModalInstance.close();
            }

            private onDistributionGroupSelect(distributionGroup) {
                this.vm.selectedDistributionGroup = distributionGroup;
            }

            //CONTACT LIST DEFINITIONS
            private dataPager(pageSize: number, pageNum: number, _: Date, filters: any, sort: uic.types.ISort) {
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

            //NEW CONTACT FORM call backs
            contactFormCallback(form: ng.IFormController) {
                this.vm.contactForm = form;
            }

            saveContact() {
                this.vm.contactSaving.value = true;

                return this.contactDetailControllerService
                    .save(this.detailsVm, this.vm.contactForm)
                    .then(result => {
                        if (!result.successful) throw result;
                        const id = result.createdIds[0];
                        if (!id) throw result;
                        this.detailsVm.contact.id = id;
                        const recipients = {
                            source: this.vm.addSignerSource,
                            newContact: this.detailsVm.contact
                        } as IAddSignerResult;
                        this.$uibModalInstance.close(recipients);
                    }).catch(err => {
                        if (err == null) {
                            //this.uiAlertsService.danger("There are missing or invalid fields required for save. See the fields indicated below.");
                        } else {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.createErrorAlert(err);
                        }
                    }).finally(() => this.vm.contactSaving.value = false);
            }
        }

        angular.module('admin.documentManagement')
            .controller('adminDocMgmtAddSignersController', DocumentManagementAddSignersController);
    })();
}