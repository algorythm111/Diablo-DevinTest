"use strict";
var admin;
(function (admin) {
    var documentManagement;
    (function (documentManagement) {
        (function () {
            angular.module('admin.documentManagement').service('docMgmtSvc', [
                "docMgmtGatewaySvc",
                function (docMgmtGatewaySvc) { return new DocumentManagementService(docMgmtGatewaySvc); }
            ]);
            var DocumentManagementService = /** @class */ (function () {
                function DocumentManagementService(docMgmtGatewaySvc) {
                    this.docMgmtGatewaySvc = docMgmtGatewaySvc;
                }
                DocumentManagementService.prototype.createPackage = function (packageId, docPackage) {
                    return this.docMgmtGatewaySvc.createPackage(packageId, docPackage);
                };
                return DocumentManagementService;
            }());
        })();
    })(documentManagement = admin.documentManagement || (admin.documentManagement = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.documentManagement.svc.docMgmtService.js.map