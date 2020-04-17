(function () {
    angular.module("admin.documentManagement")
        .controller("adminDocumentManagementHeaderController", ctrlFn);

    ctrlFn.$inject = [ "$scope", "uiAlertsService", "$confirm", "$window", "$sessionStorage", "$localStorage", "$state", "$uibModal", "$q", "roleEnum"];
    function ctrlFn($scope, uiAlertsService, $confirm, $window, $sessionStorage, $localStorage, $state, $uibModal, $q, roleEnum) {
        var vm = this;

        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }

        vm.localStorage = $localStorage["userProfileLocal"];
        vm.accessibleMenus = vm.localStorage["accessibleMenus"];

        vm.currentState = $state;

        vm.actionList = [
            {
                displayName: "TEST 1 ",
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                safeForReadOnly: false
            }
        ];

    }
})();