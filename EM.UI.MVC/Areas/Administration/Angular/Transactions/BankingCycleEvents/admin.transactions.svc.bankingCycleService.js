(function () {
    angular.module("admin.transactions").service("bankingCycleService", serviceFn);

    serviceFn.$inject = ["bankingCycleGateway"];

    function serviceFn(bankingCycleGateway) {
        var me = this;

        me.getProcessedBankings = function() {
            var getPromise = bankingCycleGateway.getProcessedBankings();
            return getPromise;
        }

        me.resetBankingevents = function (bankingEventDTOs) {
            var putPromise = bankingCycleGateway.resetBankingevents(bankingEventDTOs);
            return putPromise;
        }


    }
})();