namespace admin.documentManagement {
    (function () {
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

            public static readonly $inject = [
                "$uibModalInstance",
                "settings.company.contacts.contactListControllerService",
                "settings.company.contacts.contactDetailControllerService",
                "settings.company.contacts.contactService",
                "$q",
                "uiAlertsService",
                "validationService",
                "packageType",
                'maxCount',
            ];

            constructor(
                private $uibModalInstance: any,
                private contactListControllerService: settings.company.contacts.CompanyContactListControllerService,
                private contactDetailControllerService: settings.company.contacts.ContactDetailControllerService,
                private contactService: settings.company.contacts.CompanyContactService,
                private $q: ng.IQService,
                private uiAlertsService: uic.UiAlertsService,
                private validationService: any,
                public packageType: string, // 'packageType' is used in the template
                public maxCount: number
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

                //datafetch for distribution groups
                let distributionGroupsPromise = this.contactService.getDistributionGroups()
                    .then(results => this.vm.distributionGroups = results.data.lookupValues);
                this.$q.all([distributionGroupsPromise])
                    .finally(() => this.vm.loading = false);

                this.contactDetailControllerService.getBlankContactVm()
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


            private addSelectedEquityholders() {
                let recipients: IAddSignerResult = {
                    source: this.vm.addSignerSource,
                    participantSigners: this.vm.participantSelectedRows,
                    contactSigners: null,
                    distributionGroup: null,
                    newContact: null
                };
                this.$uibModalInstance.close(recipients);
            };

            private addSelectedCompanyContacts() {
                let recipients: IAddSignerResult = {
                    source: this.vm.addSignerSource,
                    participantSigners: null,
                    contactSigners: this.listVm.selectedContacts,
                    distributionGroup: null,
                    newContact: null
                };
                this.$uibModalInstance.close(recipients);
            };

            private addDistributionGroup() {
                let recipients: IAddSignerResult = {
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
            private dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort) {
                return this.contactListControllerService.dataPager(pageSize, pageNum, asOfDat, filters, sort, this.listVm);
            }

            //NEW CONTACT FORM call backs
            contactFormCallback(form: ng.IFormController) {
                this.vm.contactForm = form;
            }

            saveContact() {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.addNewAlert({
                    type: "info",
                    message: "Saving..."
                });
                this.vm.contactSaving.value = true;

                return this.contactDetailControllerService.save(this.detailsVm, this.validationService, this.vm.contactForm)
                    .then(contact => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({
                            type: "success",
                            message: "Created Contact"
                        });
                        this.detailsVm.contact = contact;
                        //Close modal
                        let recipients: IAddSignerResult = {
                            source: this.vm.addSignerSource,
                            participantSigners: null,
                            contactSigners: null,
                            distributionGroup: null,
                            newContact: this.detailsVm.contact
                        };
                        this.$uibModalInstance.close(recipients);
                    }).catch(invalid => { // invalid here represents the response from server
                        this.uiAlertsService.clearAlerts();
                        if (invalid) {
                            this.uiAlertsService.addNewAlert({
                                type: "danger",
                                message: "Failed to create contact"
                            });
                        } else {
                            this.uiAlertsService.addNewAlert({
                                type: "danger",
                                message: "There are missing or invalid fields required for save. See the fields indicated below."
                            });
                        }
                    }).finally(() => this.vm.contactSaving.value = false);
            }
        }

        angular.module('admin.documentManagement')
            .controller('adminDocMgmtAddSignersController', DocumentManagementAddSignersController);
    })();
}