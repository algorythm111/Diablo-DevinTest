"use strict";
(function () {
    angular.module("admin.transactions").service("bankingCycleService", serviceFn);
    serviceFn.$inject = ["bankingCycleGateway", "$localStorage"];
    function serviceFn(bankingCycleGateway, $localStorage) {
        var me = this;
        me.sharePrecision = $localStorage.userProfileLocal.sharePrecision;
        me.formatShareNumber = function () {
            return 'formatNumberLocale:' + me.sharePrecision;
        };
        me.getProcessedBankings = function () {
            var getPromise = bankingCycleGateway.getProcessedBankings();
            return getPromise;
        };
        me.resetBankingevents = function (bankingEventDTOs) {
            var putPromise = bankingCycleGateway.resetBankingevents(bankingEventDTOs);
            return putPromise;
        };
    }
})();
//# sourceMappingURL=admin.transactions.svc.bankingCycleService.js.map