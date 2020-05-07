namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddSignersController', [
            "$scope",
            "$state",
            "docMgmtSvc",
            "$uibModalInstance",
            ($scope, $state, docMgmtSvc, $uibModalInstance) => new DocumentManagementAddSignersController($scope, $state, docMgmtSvc, $uibModalInstance)]);

        interface IDocumentManagementAddSignersControllerScope extends ng.IScope {
            addSignerSource: string,
            onSignerSourceSelectionChange: () => void,
            participantSelectedRows: [];
            addSelectedEquityholders: () => void,
            closeModal: () => void
        }

        class DocumentManagementAddSignersController implements ng.IController {

            constructor(private $scope: IDocumentManagementAddSignersControllerScope,
                $state: any,
                private docMgmtSvc: IDocumentManagementService,
                private $uibModalInstance: any) {
                $scope.addSignerSource = "P";

                $scope.participantSelectedRows = [];

                this.$scope.onSignerSourceSelectionChange = this.onSignerSourceSelectionChange.bind(this);
                this.$scope.addSelectedEquityholders = this.addSelectedEquityholders.bind(this);
                this.$scope.closeModal = this.closeModal.bind(this);
            }

            private onSignerSourceSelectionChange(value) {
                console.log(value);
            }


            private addSelectedEquityholders() {
                //console.log("add signers method parameter: ", rows);
                console.log("add signers scope property: ", this.$scope.participantSelectedRows);
                this.$uibModalInstance.close(this.$scope.participantSelectedRows);
            };

            private closeModal() {
                this.$uibModalInstance.close();
            }
        }

    })();
}