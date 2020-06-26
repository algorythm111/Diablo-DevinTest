namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddPlanLinkController', [
            "$uibModalInstance",
            ($uibModalInstance) =>
                new DocumentManagementAddGrantLinkController($uibModalInstance)]);

        class DocumentManagementAddGrantLinkController implements ng.IController {
            vm: {
                planSelectedRows: any
            };
            actions: {
                closeModal: () => void,
                addSelectedPlans: () => void,
            };

            constructor(
                private $uibModalInstance: any) {

                this.actions = {
                    addSelectedPlans: this.addSelectedPlans.bind(this),
                    closeModal: this.closeModal.bind(this),
                };
                this.vm = {
                    planSelectedRows: [],
                }
            }
            private closeModal() {
                this.$uibModalInstance.close();
            }

            private addSelectedPlans() {
                this.$uibModalInstance.close(this.vm.planSelectedRows);
            };

        }
    })();
}