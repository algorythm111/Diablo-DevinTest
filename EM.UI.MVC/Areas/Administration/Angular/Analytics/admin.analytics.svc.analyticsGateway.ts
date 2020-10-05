namespace admin.analytics {
    (function () {
        angular.module("admin.analytics")
            .service("analyticsGatewaySvc", svcFn);

        svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
        function svcFn($resource, gatewaySvc, $q) {
            var me = this;

            // #region Outcome Scenarios
            me.getOutcomeScenarios = function () {
                var resourse = gatewaySvc.createResource('/EM/api/capTableAnalytics/OutcomeScenarios');
                return resourse.query().$promise;
            }
            me.getOutcomeScenario = function (scenarioId) {
                var resourse = gatewaySvc.createResourceWithParams('/EM/api/capTableAnalytics/OutcomeScenarios', { id: scenarioId });
                return resourse.query().$promise;
            }
            me.createOutcomeScenario = function (outcomeScenario) {
                var resourse = gatewaySvc.createResource('/EM/api/capTableAnalytics/OutcomeScenarios');
                return resourse.set(outcomeScenario).$promise;
            }
            me.deleteOutcomeScenario = function (scenarioId) {
                var resourse = gatewaySvc.createResourceWithParams('/EM/api/capTableAnalytics/OutcomeScenarios', { id: scenarioId });
                return resourse.delete().$promise;
            }
            // #endregion

            //#region Carve Outs
            me.getCarveOuts = function () {
                var resourse = gatewaySvc.createResource('/EM/api/analytics/carveouts');
                return resourse.query().$promise;
            }

            me.getCarveOut = function (carveOutId) {
                var resourse = gatewaySvc.createResourceWithParams('/EM/analytics/carveout/:id', { id: carveOutId });
                return resourse.query().$promise;
            }

            me.createCarveOut = function (carveOut) {
                var resourse = gatewaySvc.createResource('/EM/api/analytics/carveout');
                return resourse.set(carveOut).$promise;
            }

            me.deleteCarveOut = function (carveOutId) {
                var resourse = gatewaySvc.createResourceWithParams('/EM/api/analytics/carveout/:id', { id: carveOutId });
                return resourse.delete().$promise;
            }
            //#endregion

        }

    })();
}
