(function () {
    angular.module("settings.esppforfeiturepercentage").service("settingsEsppForfeiturePercentageGateway", svcFn);

    svcFn.$inject = ["gatewaySvc", "$q"];

    function svcFn(gatewaySvc, $q) {
        var me = this;
        me.getEsppForfeiturePercentageListPromise = function () {
            var resource = gatewaySvc.createResource("/em/api/espp/forfeiturepercentage");
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }
        me.deleteEsppForfeiturePercentagePromise = function (forfeitureExpPctId) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/forfeiturepercentage/:forfeitureExpPctId", { forfeitureExpPctId: forfeitureExpPctId }, false);
            return resource.delete().$promise;
        }
        me.updateEsppForfeiturePercentagePromise = function (forfeiturePercent) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/espp/forfeiturepercentage/detail/:forfeitureExpPctId', { forfeitureExpPctId: forfeiturePercent.forfeitureExpPctId }, false);
            return resource.update(forfeiturePercent).$promise;
        }

        me.getEsppForfeiturePercentagePromise = function (forfeitureExpPctId) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/espp/forfeiturepercentage/detail/:forfeitureExpPctId', { forfeitureExpPctId: forfeitureExpPctId });
            return resource.query().$promise;
        }

        me.createEsppForfeiturePercentagePromise = function (forfeiturePercent) {
            var resource = gatewaySvc.createResource('/EM/api/espp/forfeiturepercentage');
            return resource.set(forfeiturePercent).$promise;
        }

        me.getForfeitureOptionsPromise = function() {
            var resource = gatewaySvc.createResource("/em/api/espp/forfeitureoptions");
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

    }
})();