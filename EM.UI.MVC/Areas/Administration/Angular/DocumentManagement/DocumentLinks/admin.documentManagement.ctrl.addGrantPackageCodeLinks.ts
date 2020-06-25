namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddGrantPackageCodeLinkController', [
            "$uibModalInstance",
            ($uibModalInstance) =>
                new DocumentManagementAddGrantPackageCodeController($uibModalInstance)]);

        class DocumentManagementAddGrantPackageCodeController implements ng.IController {
            vm: {
                grantPackageCodeSelectedRows: any
            };
            actions: {
                closeModal: () => void,
                addSelectedGrantPacakgeCodes: () => void,
            };

            constructor(
                private $uibModalInstance: any) {

                this.actions = {
                    addSelectedGrantPacakgeCodes: this.addSelectedGrantPacakgeCodes.bind(this),
                    closeModal: this.closeModal.bind(this),
                };
                this.vm = {
                    grantPackageCodeSelectedRows: [],
                }

                //datafetch for distribution groups
                let distributionGroupsPromise = this.contactService.getDistributionGroups()
                    .then(results => this.vm.distributionGroups = results.data.lookupValues);
                this.$q.all([distributionGroupsPromise])
                    .finally(() => this.vm.loading = false);
            }
            private closeModal() {
                this.$uibModalInstance.close();
            }

            private addSelectedGrantPacakgeCodes() {
                this.$uibModalInstance.close(this.vm.grantPackageCodeSelectedRows);
            };

        }
    })();
}