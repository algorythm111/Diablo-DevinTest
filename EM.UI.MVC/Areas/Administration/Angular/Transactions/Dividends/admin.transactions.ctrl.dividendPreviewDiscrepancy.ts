(function () {

    'use strict';

    angular.module("admin.transactions").controller("adminTransactionsDividendPreviewDiscrepancyController", ctrlFn);

    ctrlFn.$inject = ["modalAlertService", "$uibModalInstance", "preview", "$scope"];

    function ctrlFn(
        modalAlertService,
        $uibModalInstance,
        preview,
        $scope,
    ) {
        modalAlertService.clearAlerts();
        $scope.preview = {};
        $scope.preview = preview;
        this.close = function () {
            $uibModalInstance.close();
        }
    }
})();