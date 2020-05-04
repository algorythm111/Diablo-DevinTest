"use strict";
var admin;
(function (admin) {
    var documentManagement;
    (function (documentManagement) {
        (function () {
            'use strict';
            angular.module('admin.documentManagement').controller('adminDocumentLibraryController', [
                "$scope",
                "$state", function ($scope, $state) { return new DocumentLibraryController($scope, $state); }
            ]);
            var DocumentLibraryController = /** @class */ (function () {
                function DocumentLibraryController($scope, $state) {
                    this.$scope = $scope;
                    currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTLIBRARY");
                }
                return DocumentLibraryController;
            }());
        })();
    })(documentManagement = admin.documentManagement || (admin.documentManagement = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.documentManagement.ctrl.documentLibrary.js.map