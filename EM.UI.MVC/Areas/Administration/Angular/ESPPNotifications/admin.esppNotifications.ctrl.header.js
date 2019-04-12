(function () {
    'use strict';

    angular.module("admin.esppNotifications").controller("esppNotificationsHeaderController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "$localStorage"];
    function headerControlFunction($scope, $localStorage) {
        var vm = this;
        
        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        vm.localStorage = $localStorage["userProfileLocal"];
        vm.accessibleMenus = vm.localStorage["accessibleMenus"];
        vm.currentContext = window.currentContext;
    }

})();