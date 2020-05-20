namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddSignersController', [
            "docMgmtSvc",
            "$uibModalInstance",
            "settings.company.contacts.contactListControllerService",
            "settings.company.contacts.contactDetailControllerService",
            "settings.company.contacts.contactService",
            "$q",
            "uiAlertsService",
            "validationService",
            "packageType",
            (docMgmtSvc, $uibModalInstance, contactListControllerService, createContactControllerService, contactService, $q, uiAlertsService, validationService, packageType) =>
                new DocumentManagementAddSignersController(docMgmtSvc, $uibModalInstance, contactListControllerService, createContactControllerService, contactService, $q, uiAlertsService, validationService, packageType)]);

        class DocumentManagementAddSignersController implements ng.IController {
            listVm: settings.company.contacts.ICompanyContactListVM = null;
            vm: {
                contactListActionList: settings.company.contacts.ICallbackAction[],
                newContactActionList: settings.company.contacts.ICallbackAction[],
                addSignerSource: string,
                participantSelectedRows: [],
                distributionGroups: settings.company.dtos.ILookupValueDto[],
                selectedDistributionGroup: settings.company.dtos.ILookupValueDto,
                loading: boolean,
                contactForm: ng.IFormController,
                contactSaving: uic.interfaces.IBindable<boolean>,
                columnDefs: settings.company.contacts.IColumnDefinition[]
            };
            detailsVm: settings.company.contacts.IContactDetailVM;
            actions: {
                dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort) => ng.IHttpPromise<settings.company.contacts.ICompanyContactVM>,
                addSelectedCompanyContacts: () => void,
                onSignerSourceSelectionChange: () => void,
                addSelectedEquityholders: () => void,
                closeModal: () => void,
                addDistributionGroup: () => void,
                onDistributionGroupSelect: (distributionGroup: settings.company.dtos.ILookupValueDto) => void,
                contactFormFn: (form: ng.IFormController) => void;
            };

            constructor(
                private docMgmtSvc: IDocumentManagementService,
                private $uibModalInstance: any,
                private contactListControllerService: settings.company.contacts.ICompanyContactListControllerService,
                private contactDetailControllerService: settings.company.contacts.IContactDetailControllerService,
                private contactService: settings.company.contacts.ICompanyContactService,
                private $q: ng.IQService,
                private uiAlertsService: any,
                private validationService: any,
                private packageType: string) {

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
                            disabled: false
                        }
                    ],
                    newContactActionList: [
                        {
                            displayName: "SAVE AND ADD",
                            action: this.saveContact.bind(this),
                            disabled: false
                        }
                    ],
                    columnDefs: [
                        { field: "displayName", displayName: "NAME", visible: true, minWidth: 300 },
                        { field: "equityHolderCode", displayName: "PARTICIPANT ID", visible: true, minWidth: 300 },
                        { field: "jobTitle.value", displayName: "TITLE", visible: true, filter: { type: "select" } },
                        { field: "distributionGroupsDisplay", displayName: "DISTRIBUTION GROUP", visible: true, filter: { type: "select" }, minWidth: 300 },
                        { field: "companyName", displayName: "COMPANY NAME", visible: false },
                        { field: "email", displayName: "EMAIL", visible: true, minWidth: 300 },
                        { field: "phone", displayName: "MOBILE PHONE", visible: true },
                        { field: "activeVm", displayName: "IS ACTIVE", visible: true, type: "boolean", filter: { type: "select" } },
                        { field: "authTypeDetails.description", displayName: "DEFAULT AUTHENTICATION", visible: true, filter: { type: "select" } }],
                    addSignerSource : "P",
                    participantSelectedRows: [],
                    distributionGroups: [],
                    selectedDistributionGroup: null,
                    loading: true,
                    contactForm: null,
                    contactSaving: { value: false }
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

            private onSignerSourceSelectionChange(value) {
                this.vm.participantSelectedRows = [];
            }


            private addSelectedEquityholders() {
                let signers: IAddSignerResult = {
                    source: this.vm.addSignerSource,
                    participantSigners: this.vm.participantSelectedRows,
                    contactSigners: null,
                    distributionGroup: null,
                    newContact: null
                };
                this.$uibModalInstance.close(signers);
            };

            private addSelectedCompanyContacts() {
                let signers: IAddSignerResult = {
                    source: this.vm.addSignerSource,
                    participantSigners: null,
                    contactSigners: this.listVm.selectedContacts,
                    distributionGroup: null,
                    newContact: null
                };
                this.$uibModalInstance.close(signers);
            };

            private addDistributionGroup() {
                let signers: IAddSignerResult = {
                    source: this.vm.addSignerSource,
                    participantSigners: null,
                    contactSigners: null,
                    distributionGroup: this.vm.selectedDistributionGroup,
                    newContact: null
                };
                this.$uibModalInstance.close(signers);
            }

            private closeModal() {
                this.$uibModalInstance.close();
            }

            private onDistributionGroupSelect(distributionGroup) {
                this.vm.selectedDistributionGroup = distributionGroup;
            }

            //CONTACT LIST DEFINITIONS
            private dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort) {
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
                        let signers: IAddSignerResult = {
                            source: this.vm.addSignerSource,
                            participantSigners: null,
                            contactSigners: null,
                            distributionGroup: null,
                            newContact: this.detailsVm.contact
                        };
                        this.$uibModalInstance.close(signers);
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

    })();
}