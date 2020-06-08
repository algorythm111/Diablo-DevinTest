"use strict";
var admin;
(function (admin) {
    var documentManagement;
    (function (documentManagement) {
        (function () {
            angular.module('admin.documentManagement').controller('adminDocMgmtAddEquityHolderLinkController', [
                "docMgmtSvc",
                "$uibModalInstance",
                "$q",
                "uiAlertsService",
                "validationService",
                function (docMgmtSvc, $uibModalInstance, $q, uiAlertsService, validationService) {
                    return new DocumentManagementAddEquityHolderDocumentLinkController(docMgmtSvc, $uibModalInstance, $q, uiAlertsService, validationService);
                }
            ]);
            var DocumentManagementAddEquityHolderDocumentLinkController = /** @class */ (function () {
                function DocumentManagementAddEquityHolderDocumentLinkController(docMgmtSvc, $uibModalInstance, $q, uiAlertsService, validationService) {
                    this.docMgmtSvc = docMgmtSvc;
                    this.$uibModalInstance = $uibModalInstance;
                    this.$q = $q;
                    this.uiAlertsService = uiAlertsService;
                    this.validationService = validationService;
                    this.actions = {
                        addSelectedEquityholders: this.addSelectedEquityholders.bind(this),
                        closeModal: this.closeModal.bind(this),
                    };
                    this.vm = {
                        participantSelectedRows: [],
                    };
                }
                DocumentManagementAddEquityHolderDocumentLinkController.prototype.closeModal = function () {
                    this.$uibModalInstance.close();
                };
                DocumentManagementAddEquityHolderDocumentLinkController.prototype.addSelectedEquityholders = function () {
                    this.$uibModalInstance.close(this.vm.participantSelectedRows);
                };
                ;
                return DocumentManagementAddEquityHolderDocumentLinkController;
            }());
        })();
    })(documentManagement = admin.documentManagement || (admin.documentManagement = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.documentManagement.ctrl.addEquityHolderDocumentLink.js.map