(function () {

    'use strict';

    angular.module("settings.util").service("perfcyclesSvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["$resource", "perfcyclesGatewaySvc", "gatewaySvc"];

    function svcFn($resource, perfcyclesGatewaySvc, gatewaySvc) {
        var me = this;

        me.perfcycleOptions = {};
        me.perfcycleOptions.units = ["Day(s)", "Month(s)", "Quarter(s)", "Year(s)"];

        //  get
        me.getPerfcycleParameters = function () {
            var getPromise = perfcyclesGatewaySvc.getPerfcycleParameters();
            return getPromise;
        }

        me.getPerfcycleParameter = function (perfcycleId) {
            var getPromise = perfcyclesGatewaySvc.getPerfcycleParameter(perfcycleId);
            return getPromise;
        }

        me.getStockPlans = function() {
            var getPromise = perfcyclesGatewaySvc.getStockPlans();
            return getPromise;
        }

        // create 
        me.createPerfcycleParameter = function (perfcycle) {
            var createPromise = perfcyclesGatewaySvc.createPerfcycleParameter(perfcycle);
            return createPromise;
        }

        // update 
        me.updatePerfcycleParameter = function (perfcycle, perfcycleId) {
            var updatePromise = perfcyclesGatewaySvc.updatePerfcycleParameter(perfcycle, perfcycleId);
            return updatePromise;
        }

        // delete 
        me.deletePerfcycleParameter = function (perfcycleId) {
            var deletePromise = perfcyclesGatewaySvc.deletePerfcycleParameter(perfcycleId);
            return deletePromise;
        }

      

    };
})();