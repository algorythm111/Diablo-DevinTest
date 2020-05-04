"use strict";
var admin;
(function (admin) {
    var documentManagement;
    (function (documentManagement) {
        (function () {
            angular.module('admin.documentManagement')
                .service('docMgmtGatewaySvc', ["gatewaySvc", function (gatewaySvc) { return new DocumentManagementGateway(gatewaySvc); }]);
            var DocumentManagementGateway = /** @class */ (function () {
                function DocumentManagementGateway(gatewaySvc) {
                    this.gatewaySvc = gatewaySvc;
                }
                DocumentManagementGateway.prototype.createPackage = function (packageId, docPackage) {
                    var apiResource = this.gatewaySvc.createPostWithMultipleFiles('/em/api/documentmanagement/:packageId/upload', { packageId: packageId });
                    var postPromise = apiResource.set(docPackage).$promise;
                    return postPromise;
                };
                return DocumentManagementGateway;
            }());
        })();
    })(documentManagement = admin.documentManagement || (admin.documentManagement = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.documentManagement.svc.docMgmtGateway.js.map