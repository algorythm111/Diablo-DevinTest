(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsRSEventConfirmController', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance", "$scope", "eventType", "processedType", "eventsProcessed", "rsuDeferralsProcessed", "securityIssuesProcessed", "showingExtraInfo"];
    function ctrlFn($uibModalInstance, $scope, eventType, processedType, eventsProcessed, rsuDeferralsProcessed, securityIssuesProcessed, showingExtraInfo) {

        var vm = this;

        vm.eventType = eventType;
        vm.processedType = processedType;
        vm.eventsProcessed = eventsProcessed;
        vm.rsuDeferralsProcessed = rsuDeferralsProcessed;
        vm.securityIssuesProcessed = securityIssuesProcessed;
        vm.showingExtraInfo = showingExtraInfo;

        vm.okAndRedirect = function () {
            window.location.href = '/em/Administration/Transactions/Index#/Transactions';
        }

    }


})();