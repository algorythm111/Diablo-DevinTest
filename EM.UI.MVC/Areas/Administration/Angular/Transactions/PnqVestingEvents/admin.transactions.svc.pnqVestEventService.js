"use strict";
(function () {
    angular.module("admin.transactions").service("pnqVestEventService", serviceFn);
    serviceFn.$inject = ["pnqVestEventGateway", "$localStorage"];
    function serviceFn(pnqVestEventGateway, $localStorage) {
        var me = this;
        me.sharePrecision = $localStorage.userProfileLocal.sharePrecision;
        me.formatShareNumber = function () {
            return 'formatNumberLocale:' + me.sharePrecision;
        };
        me.getpnqVestEvents = function (pageSize, pageNum, filters, sort) {
            var getPromise = pnqVestEventGateway.getpnqVestEvents(pageSize, pageNum, filters, sort);
            return getPromise;
        };
        me.resetPnqEvents = function (pnqIds) {
            var putPromise = pnqVestEventGateway.resetPnqEvents(pnqIds);
            return putPromise;
        };
    }
})();
//# sourceMappingURL=admin.transactions.svc.pnqVestEventService.js.map