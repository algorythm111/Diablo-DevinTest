(function () {
    angular.module("admin.transactions").service("pnqVestEventService", serviceFn);

    serviceFn.$inject = ["pnqVestEventGateway"];

    function serviceFn(pnqVestEventGateway) {
        var me = this;

        me.getpnqVestEvents = function (pageSize, pageNum, filters, sort) {
            var getPromise = pnqVestEventGateway.getpnqVestEvents(pageSize, pageNum, filters, sort);
            return getPromise;
        }

        me.resetPnqEvents = function (pnqIds) {
            var putPromise = pnqVestEventGateway.resetPnqEvents(pnqIds);
            return putPromise;
        }


    }
})();