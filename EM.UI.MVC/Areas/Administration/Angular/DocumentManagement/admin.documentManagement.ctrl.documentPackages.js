"use strict";
var admin;
(function (admin) {
    var documentManagement;
    (function (documentManagement) {
        (function () {
            'use strict';
            angular.module('admin.documentManagement').controller('adminDocumentPackagesController', [
                "$scope",
                "$state", function ($scope, $state) { return new DocumentPackagesController($scope, $state); }
            ]);
            var DocumentPackagesController = /** @class */ (function () {
                function DocumentPackagesController($scope, $state) {
                    this.$scope = $scope;
                    currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES");
                }
                return DocumentPackagesController;
            }());
        })();
    })(documentManagement = admin.documentManagement || (admin.documentManagement = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.documentManagement.ctrl.documentPackages.js.map