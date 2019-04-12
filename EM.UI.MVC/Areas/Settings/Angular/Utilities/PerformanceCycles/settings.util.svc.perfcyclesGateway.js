(function () {

    'use strict';

    angular.module("settings.util").service("perfcyclesGatewaySvc", svcFn);

    svcFn.$inject = ["gatewaySvc", "$q"];
    function svcFn(gatewaySvc, $q) {
        var me = this;

        // get performance cycles
        me.getPerfcycleParameters = function () {
            var getPromise = gatewaySvc.createResource('/EM/api/award/perfcycles');
            return getPromise.query().$promise;
        }

        me.getPerfcycleParameter = function (perfcycleId) {
            var getPromise = gatewaySvc.createResourceWithParams('/EM/api/award/perfcycles/:id', { id: perfcycleId });
            return getPromise.query().$promise;
        }

        me.getStockPlans = function() {
            var getPromise = gatewaySvc.createResource('/EM/api/award/perfcycles/plans');
            return getPromise.query().$promise;
        }

        // create
        me.createPerfcycleParameter = function (perfcycle) {
            var createPromise = gatewaySvc.createResource('/EM/api/award/perfcycles');
            return createPromise.set(perfcycle).$promise;
        }

        // update
        me.updatePerfcycleParameter = function (perfcycle, perfcycleId) {
            var updatePromise = gatewaySvc.createResourceWithParams('/EM/api/award/perfcycles/:id/detail', { id: perfcycleId});
            return updatePromise.update(perfcycle).$promise;
        }

        // delete
        me.deletePerfcycleParameter = function (perfcycleId) {
            var deletePromise = gatewaySvc.createResourceWithParams('/EM/api/award/perfcycles/:id', { id: perfcycleId });
            return deletePromise.delete().$promise;
        }

    };

})();