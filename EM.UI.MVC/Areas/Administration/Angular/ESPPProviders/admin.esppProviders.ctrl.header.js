"use strict";
(function () {
    'use strict';
    angular.module("admin.esppProviders").controller("esppProvidersController", headerControlFunction);
    headerControlFunction.$inject = ["$scope", "$localStorage", "$state"];
    function headerControlFunction($scope, $localStorage, $state) {
        var vm = this;
        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        vm.localStorage = $localStorage["userProfileLocal"];
        vm.accessibleMenus = vm.localStorage["accessibleMenus"];
        vm.currentContext = window.currentContext;
        $scope.$watch(function () {
            return $state.$current.name;
        }, function (newState, oldState) {
            if (newState === 'Configuration') {
                vm.showConfigureTab = true;
            }
            else if (oldState === 'Configuration' && newState !== 'Configuration') {
                vm.showConfigureTab = false;
            }
        });
    }
})();
//# sourceMappingURL=admin.esppProviders.ctrl.header.js.map