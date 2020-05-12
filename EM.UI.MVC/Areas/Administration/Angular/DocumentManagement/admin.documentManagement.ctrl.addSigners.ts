namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddSignersController', [
            "$state",
            "docMgmtSvc",
            "$uibModalInstance",
            "settings.company.contacts.contactListControllerService",
            "settings.company.contacts.contactService",
            "$q",
            ($state, docMgmtSvc, $uibModalInstance, contactListControllerService, contactService, $q) =>
                new DocumentManagementAddSignersController($state, docMgmtSvc, $uibModalInstance, contactListControllerService, contactService, $q)]);


        class DocumentManagementAddSignersController implements ng.IController {
            listVm: settings.company.contacts.ICompanyContactListVM = null;
            vm: {
                actionList: settings.company.contacts.IListAction[],
                addSignerSource: string,
                participantSelectedRows: [],
                distributionGroups: settings.company.dtos.ILookupValueDto[],
                selectedDistributionGroup: any,
                loading: boolean,
            };
            actions: {
                dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort) => ng.IHttpPromise<settings.company.contacts.ICompanyContactVM>,
                addSelectedCompanyContacts: () => void,
                onSignerSourceSelectionChange: () => void,
                addSelectedEquityholders: () => void,
                closeModal: () => void,
                addDistributionGroup: () => void,
                onDistributionGroupSelect: (distributionGroup: any) => void
            };

            constructor($state: any,
                private docMgmtSvc: IDocumentManagementService,
                private $uibModalInstance: any,
                private contactListControllerService: settings.company.contacts.ICompanyContactListControllerService,
                private contactService: settings.company.contacts.ICompanyContactService,
                private $q: ng.IQService) {

                this.actions = {
                    dataPager: this.dataPager.bind(this),
                    addSelectedCompanyContacts: this.addSelectedCompanyContacts.bind(this),
                    onSignerSourceSelectionChange: this.onSignerSourceSelectionChange.bind(this),
                    addSelectedEquityholders: this.addSelectedEquityholders.bind(this),
                    closeModal: this.closeModal.bind(this),
                    addDistributionGroup: this.addDistributionGroup.bind(this),
                    onDistributionGroupSelect: this.onDistributionGroupSelect.bind(this)
                }

                this.vm = {
                    actionList: [
                        {
                            displayName: "Add Selected",
                            action: this.actions.addSelectedCompanyContacts,
                            disabled: false
                        }
                    ],
                    addSignerSource : "P",
                    participantSelectedRows: [],
                    distributionGroups: [],
                    selectedDistributionGroup: {},
                    loading: true

                };

                this.listVm = this.contactListControllerService.getViewModel();

                //datafetch for distribution groups
                let distributionGroupsPromise = this.contactService.getDistributionGroups()
                    .then(results => this.vm.distributionGroups = results.data.lookupValues);
                this.$q.all([distributionGroupsPromise])
                    .finally(() => this.vm.loading = false);
              
            }

            private onSignerSourceSelectionChange(value) {
                this.vm.participantSelectedRows = [];
            }


            private addSelectedEquityholders() {
                console.log("add signers scope property: ", this.vm.participantSelectedRows);
                this.$uibModalInstance.close({ signers: this.vm.participantSelectedRows, source: this.vm.addSignerSource });
            };

            private addSelectedCompanyContacts() {
                console.log("add signers scope property for contact signers: ", this.listVm.selectedContacts);
                this.$uibModalInstance.close({ signers: this.listVm.selectedContacts, source: this.vm.addSignerSource });
            };

            private addDistributionGroup() {
                this.$uibModalInstance.close({ signers: this.vm.selectedDistributionGroup, source: this.vm.addSignerSource });
            }

            private closeModal() {
                this.$uibModalInstance.close();
            }

            private onDistributionGroupSelect(distributionGroup) {
                this.vm.selectedDistributionGroup = distributionGroup;
                console.log(this.vm.selectedDistributionGroup);
            }

            //CONTACT LIST DEFINITIONS
            private dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort) {
                return this.contactListControllerService.dataPager(pageSize, pageNum, asOfDat, filters, sort, this.listVm);
            }
        }

    })();
}