namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddPlanLinkController', [
            "$uibModalInstance",
            "docMgmtSvc",
            "uiAlertsService",
            "packageId",
            "packageType",
            ($uibModalInstance, docMgmtSvc, uiAlertsService, packageId, packageType) =>
                new DocumentManagementAddGrantLinkController($uibModalInstance, docMgmtSvc, uiAlertsService, packageId, packageType)]);

        class DocumentManagementAddGrantLinkController implements ng.IController {
            vm: {
                planSelectedRows: any
            };
            actions: {
                closeModal: () => void,
                addSelectedPlans: () => void,
            };

            constructor(
                private $uibModalInstance: any, 
                private docMgmtSvc: IDocumentManagementService,
                private uiAlertsService: IUiAlertsService,
                private packageId: number,
                private packageType: string) {

                this.actions = {
                    addSelectedPlans: this.addSelectedPlans.bind(this),
                    closeModal: this.closeModal.bind(this),
                };
                this.vm = {
                    planSelectedRows: [],
                }

                if(this.packageId == null) {
                    this.packageId = 0;
                }
            }
            private closeModal() {
                this.uiAlertsService.clearAlerts();
                this.$uibModalInstance.close();
            }

            private addSelectedPlans() {
                if (this.packageType === admin.documentManagement.documentPackages.PackageType.ExerciseAgreement) {
                    // The 2 is the package type enum for backend processing
                    this.docMgmtSvc.validateLinkedPlans(this.packageId, 2, this.vm.planSelectedRows)
                        .then(result => {
                            this.uiAlertsService.clearAlerts();                       
                            if (result.data.length === 0) {
                                this.$uibModalInstance.close(this.vm.planSelectedRows);
                            }else {
                                this.uiAlertsService.addNewAlert({
                                    type: "danger",
                                    message: "The following Plans(s) are already linked to an existing Exercise Agreement Package: " + result.data.join(', ')
                                });
                            }
                        })
                        .catch(error => {
                            this.uiAlertsService.createErrorAlert("Error validating plan link(s)");
                        });
                } else {
                    this.$uibModalInstance.close(this.vm.planSelectedRows);
                }
            };
        }
    })();
}