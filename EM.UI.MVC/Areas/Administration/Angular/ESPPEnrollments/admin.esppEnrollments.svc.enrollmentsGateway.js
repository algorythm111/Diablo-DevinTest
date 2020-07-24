(function () {
    angular.module("admin.esppEnrollments").service("adminEsppEnrollmentsGateway", svcFn);

    svcFn.$inject = ["gatewaySvc"];

    function svcFn(gatewaySvc) {
        var me = this;

        me.getEsppEnrollmentsPromise = function (pageSize, pageNum, filters, sort) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/enrollments", { pageNum: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return resource.query().$promise;
        }
    }
})();