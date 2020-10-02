namespace admin.analytics {
    (function () {
        angular.module("admin.analytics")
            .service("analyticsGatewaySvc", svcFn);

        svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
        function svcFn($resource, gatewaySvc, $q) {
            var me = this;

            me.getCarveOuts = function () {
                var resourse = gatewaySvc.createResource('/EM/api/equityholders');
                return resourse.query().$promise;
            }

            me.getCarveOut = function (carveOutId) {
                var resourse = gatewaySvc.createResourceWithParams('/EM/api/equityholders', { id: carveOutId });
                return resourse.query().$promise;
            }

            me.createCarveOut = function (carveOut) {
                var resourse = gatewaySvc.createResource('/EM/api/equityholders');
                return resourse.set(carveOut).$promise;
            }

            me.deleteCarveOut = function (carveOutId) {
                var resourse = gatewaySvc.createResourceWithParams('/EM/api/equityholders', { id: carveOutId });
                return resourse.delete().$promise;
            }

        }

    })();
}
