namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddSignersController', [
            "$scope",
            "$state",
            "docMgmtSvc",
            "$uibModalInstance",
            "settings.company.contacts.contactListControllerService",
            "settings.company.contacts.contactService",
            "$q",
            ($scope, $state, docMgmtSvc, $uibModalInstance, contactListControllerService, contactService, $q) =>
                new DocumentManagementAddSignersController($scope, $state, docMgmtSvc, $uibModalInstance, contactListControllerService, contactService, $q)]);

        interface IDocumentManagementAddSignersControllerScope extends ng.IScope {
            addSignerSource: string,
            onSignerSourceSelectionChange: () => void,
            participantSelectedRows: [];
            addSelectedEquityholders: () => void,
            closeModal: () => void,
            distributionGroups: setttingscompanydtos.ILookupValueDto[],
            selectedDistributionGroup: any,
            loading: boolean,
            addDistributionGroup: () => void,
            onDistributionGroupSelect: (distributionGroup: any) => void
        }

        class DocumentManagementAddSignersController implements ng.IController {
            listVm: settings.company.contacts.ICompanyContactListVM = null;
            vm: {
                actionList: settings.company.contacts.IListAction[]
            };
            actions: {
                dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: setttingscompanydtos.ISort) => ng.IHttpPromise<settings.company.contacts.ICompanyContactVM>,
                addSelectedCompanyContacts: () => void,
            };


            constructor(private $scope: IDocumentManagementAddSignersControllerScope,
                $state: any,
                private docMgmtSvc: IDocumentManagementService,
                private $uibModalInstance: any,
                private contactListControllerService: settings.company.contacts.ICompanyContactListControllerService,
                private contactService: settings.company.contacts.ICompanyContactService,
                private $q: ng.IQService) {
                $scope.addSignerSource = "P";

                $scope.participantSelectedRows = [];
                this.$scope.distributionGroups = [];
                this.$scope.loading = true;
                this.$scope.selectedDistributionGroup = {};

                this.$scope.onSignerSourceSelectionChange = this.onSignerSourceSelectionChange.bind(this);
                this.$scope.addSelectedEquityholders = this.addSelectedEquityholders.bind(this);
                this.$scope.addDistributionGroup = this.addDistributionGroup.bind(this);
                this.$scope.closeModal = this.closeModal.bind(this);
                this.$scope.onDistributionGroupSelect = this.onDistributionGroupSelect.bind(this);

                //CONTACT LIST DEFINITIONS
                this.actions = {
                    dataPager: this.dataPager.bind(this),
                    addSelectedCompanyContacts: this.addSelectedCompanyContacts.bind(this)
                }

                this.vm = {
                    actionList: [
                        {
                            displayName: "Add Selected",
                            action: this.actions.addSelectedCompanyContacts,
                            disabled: false
                        }
                    ]
                };

                this.listVm = this.contactListControllerService.getViewModel();

                //datafetch for distribution groups
                let distributionGroupsPromise = this.contactService.getDistributionGroups()
                    .then(results => this.$scope.distributionGroups = results.data.lookupValues);
                $q.all([ distributionGroupsPromise])
                    .finally(() => this.$scope.loading = false);
                
            }

            private onSignerSourceSelectionChange(value) {
                this.$scope.participantSelectedRows = [];
            }


            private addSelectedEquityholders() {
                console.log("add signers scope property: ", this.$scope.participantSelectedRows);
                this.$uibModalInstance.close({ signers: this.$scope.participantSelectedRows, source: this.$scope.addSignerSource  });
            };

            private addSelectedCompanyContacts() {
                console.log("add signers scope property for contact signers: ", this.listVm.selectedContacts);
                this.$uibModalInstance.close({ signers: this.listVm.selectedContacts, source: this.$scope.addSignerSource });
            };

            private addDistributionGroup() {
                this.$uibModalInstance.close({ signers: this.$scope.selectedDistributionGroup, source: this.$scope.addSignerSource });
            }

            private closeModal() {
                this.$uibModalInstance.close();
            }

            private onDistributionGroupSelect(distributionGroup) {
                this.$scope.selectedDistributionGroup = distributionGroup;
                console.log(this.$scope.selectedDistributionGroup);
            }

            //CONTACT LIST DEFINITIONS
            private dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: setttingscompanydtos.ISort) {
                return this.contactListControllerService.dataPager(pageSize, pageNum, asOfDat, filters, sort, this.listVm);
            }
        }

    })();
}