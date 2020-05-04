"use strict";
var admin;
(function (admin) {
    var documentManagement;
    (function (documentManagement) {
        (function () {
            angular.module("admin.documentManagement")
                .controller("adminDocumentManagementHeaderController", [
                "$scope",
                "$window",
                "$localStorage",
                "$state",
                function ($scope, $window, $localStorage, $state) { return new DocumentManagementHeaderController($scope, $window, $localStorage, $state); }
            ]);
            var DocumentManagementHeaderController = /** @class */ (function () {
                function DocumentManagementHeaderController($scope, $window, $localStorage, $state) {
                    this.$scope = $scope;
                    this.$window = $window;
                    this.$localStorage = $localStorage;
                    this.$state = $state;
                    if ($localStorage["userProfileLocal"] == null) {
                        $localStorage["userProfileLocal"] = {};
                    }
                    this.$scope.localStorage = $localStorage["userProfileLocal"];
                    this.$scope.accessibleMenus = this.$scope.localStorage["accessibleMenus"];
                    var currentState = $state;
                }
                return DocumentManagementHeaderController;
            }());
        })();
    })(documentManagement = admin.documentManagement || (admin.documentManagement = {}));
})(admin || (admin = {}));
//ctrlFn.$inject = ["$scope", "$window", "$localStorage", "$state"];
//function ctrlFn($scope, $window, $localStorage, $state) {
//    var vm = this;
//    if ($localStorage["userProfileLocal"] == null) {
//        $localStorage["userProfileLocal"] = {};
//    }
//    vm.localStorage = $localStorage["userProfileLocal"];
//    vm.accessibleMenus = vm.localStorage["accessibleMenus"];
//    vm.currentState = $state;
//}
//# sourceMappingURL=admin.documentManagement.ctrl.header.js.map