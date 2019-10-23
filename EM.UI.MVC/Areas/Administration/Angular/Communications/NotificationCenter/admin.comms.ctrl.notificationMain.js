(function () {
    'use strict';

    angular.module('admin.comms').controller('notificationMainController', dirFn);

    dirFn.$inject = ["notificationService", "$uibModal", "uiAlertsService", "$q", "$scope"];

    function dirFn(notificationService, $uibModal, uiAlertsService, $q, $scope) {

        var vm = this;

        vm.notificationService = notificationService;
        var getPromise = notificationService.getIsFeatureEnabled("Onboarding");
        getPromise.then( function( result ) {
            vm.isOnboardingFeatureEnabled = result.flagValue;
        });
    }
})();