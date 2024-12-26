(function () {

    'use strict';

    angular.module("admin.transactions").controller("adminTransactionsDividendPreviewDiscrepancyController", ctrlFn);

    ctrlFn.$inject = ["modalAlertService", "$uibModalInstance", "preview", "$scope", "dividendsService"];

    function ctrlFn(
        modalAlertService,
        $uibModalInstance,
        preview,
        $scope,
        dividendsService
    ) {
        modalAlertService.clearAlerts();
        $scope.preview = {};
        $scope.preview = preview;
        this.dividendsService = dividendsService;
        this.enableResidualColumns = this.dividendsService.enableDividendProcessingNextgen && this.dividendsService.enableResidualCarryForward
            && preview.dividend.paymentMethod && preview.dividend.paymentMethod === "Stock";
        function currencySuffix(field) {
            return field + " " + preview.securityCurrency;
        }
        if (preview.updatedDividend) {
            preview.currencyTotalPayment = currencySuffix(preview.totalPayment);
            preview.currencyPreviousResidualAmount = currencySuffix(preview.previousResidualAmount);
            preview.currencyCurrentResidualAmount = currencySuffix(preview.currentResidualAmount);
            preview.currencyUpdatedDividendTotalPayment = currencySuffix(preview.updatedDividend.totalPayment);
            preview.currencyUpdatedDividendPreviousResidualAmount = currencySuffix(preview.updatedDividend.previousResidualAmount);
            preview.currencyUpdatedDividendCurrentResidualAmount = currencySuffix(preview.updatedDividend.currentResidualAmount);
        }
        this.close = function () {
            $uibModalInstance.close();
        }
    }
})();