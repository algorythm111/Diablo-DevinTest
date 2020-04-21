(function () {
    angular.module("admin.documentManagement")
        .controller("adminDocumentManagementHeaderController", ctrlFn);

    ctrlFn.$inject = [ "$scope", "$window", "$localStorage", "$state"];
    function ctrlFn($scope, $window, $localStorage, $state) {
        var vm = this;

        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }

        vm.localStorage = $localStorage["userProfileLocal"];
        vm.accessibleMenus = vm.localStorage["accessibleMenus"];

        vm.currentState = $state;


    }
})();