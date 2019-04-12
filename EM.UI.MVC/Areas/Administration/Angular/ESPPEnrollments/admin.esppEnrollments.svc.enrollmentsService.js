(function () {
    angular.module("admin.esppEnrollments").service("adminEsppEnrollmentsService", svcFn);

    svcFn.$inject = ["adminEsppEnrollmentsGateway"];

    function svcFn(adminEsppEnrollmentsGateway) {
        var me = this;
        me.responseAsByteArray = true;
        me.gateway = adminEsppEnrollmentsGateway;
        me.isLoading = true; // spinner

        me.getEnrollmentLists = function (pageSize, pageNum, filters, sort) {
            return me.gateway.getEsppEnrollmentsPromise(pageSize, pageNum, filters, sort);
        }

        me.ExportAllEnrollmentList = function () {
            return me.gateway.ExportAllEnrollmentList(me.responseAsByteArray);
        }
    }
})();