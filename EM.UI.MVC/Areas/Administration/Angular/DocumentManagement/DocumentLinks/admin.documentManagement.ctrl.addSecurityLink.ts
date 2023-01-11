namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddSecurityLinkController', [
            "$uibModalInstance",
            "$q",
            "docMgmtSvc",
            "uiAlertsService",
            "admin.documentmanagement.documentPackages.enumDetailLookup",
            "uiGridConstants",
            "packageId",
            "packageType",
            ($uibModalInstance, $q, docMgmtSvc, uiAlertsService, enumDetailLookup, uiGridConstants, packageId, packageType) =>
                new DocumentManagementAddSecurityController($uibModalInstance, $q, docMgmtSvc, uiAlertsService, enumDetailLookup, uiGridConstants, packageId, packageType)]);

        class DocumentManagementAddSecurityController implements ng.IController {
            vm: {
                selectedRows: any,
                gridOptions: uiGrid.IGridOptionsOf<any>,
                spinner: boolean
            };
            actions: {
                closeModal: () => void,
                addSelectedSecurities: () => void,
            };

            constructor(
                private $uibModalInstance: any,
                private $q: ng.IQService,
                private docMgmtSvc: DocumentManagementService,
                private uiAlertsService: uic.UiAlertsService,
                private enumDetailLookup: admin.documentManagement.documentPackages.IEnumDetailsProvider,
                uiGridConstants: uiGrid.IUiGridConstants,
                private packageId: number,
                private packageType: string
            ) {

                this.actions = {
                    addSelectedSecurities: this.addSelectedSecurities.bind(this),
                    closeModal: this.closeModal.bind(this),
                };
                this.vm = {
                    selectedRows: [],
                    gridOptions: {
                        columnDefs: [
                            { field: "sequenceNumber", displayName: "ID NUMBER", enableColumnMenu: false, defaultSort: { direction: uiGridConstants.ASC, priority: 0 }, type: "number" },
                            { field: "displaySecurityName", displayName: "SECURITY NAME", enableColumnMenu: false },
                            { field: "tickerSymbol", displayName: "TICKER SYMBOL", enableColumnMenu: false },
                            { field: "dateCreated", displayName: "DATE CREATED", enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", type: "date", cellClass: "grid-align-center", headerCellClass: "grid-align-center" }
                        ],
                        data: null
                    },
                    spinner: true
                }

                if (this.packageId == null) {
                    this.packageId = 0;
                }

                var securitiesPromise = this.docMgmtSvc.getSecurityList()
                    .then(results => this.vm.gridOptions.data = results.data?.filter(x => x.generatedStockCertLink));
                this.$q.all([securitiesPromise])
                    .finally(() => this.vm.spinner = false);
            }

            private closeModal() {
                this.uiAlertsService.clearAlerts();
                this.$uibModalInstance.close();
            }

            private addSelectedSecurities() {
                if (this.packageType === admin.documentManagement.documentPackages.PackageType.CertificateRepresentation) {
                    this.docMgmtSvc.validateLinkedSecurities(this.packageId, this.packageType, this.vm.selectedRows)
                        .then(result => {
                            this.uiAlertsService.clearAlerts();
                            if (result.data.length === 0) {
                                this.$uibModalInstance.close(this.vm.selectedRows);
                            } else {
                                this.uiAlertsService.addNewAlert({
                                    type: "danger",
                                    message: "The following security link(s) are already linked to an existing " + this.enumDetailLookup.PackageTypeLookup[this.packageType].description + ": " + result.data.join(', ')
                                });
                            }
                        })
                        .catch(error => {
                            this.uiAlertsService.createErrorAlert("Error validating security link(s)");
                        });
                } else {
                    this.$uibModalInstance.close(this.vm.selectedRows);
                }
            };

        }
    })();
}