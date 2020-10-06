namespace admin.analytics {

    export class AnalyticsGatewayService {

        constructor(
            private $resource,
            private gatewaySvc,
            private $q
        ) {}

        // #region Outcome Scenarios
        getOutcomeScenarios = function () {
            var resourse = this.gatewaySvc.createResource('/EM/api/capTableAnalytics/OutcomeScenarios');
            return resourse.query().$promise;
        }
        getOutcomeScenario = function (scenarioId) {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/api/capTableAnalytics/OutcomeScenarios', { id: scenarioId });
            return resourse.query().$promise;
        }
        createOutcomeScenario = function (outcomeScenario) {
            var resourse = this.gatewaySvc.createResource('/EM/api/capTableAnalytics/OutcomeScenarios');
            return resourse.set(outcomeScenario).$promise;
        }
        deleteOutcomeScenario = function (scenarioId) {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/api/capTableAnalytics/OutcomeScenarios', { id: scenarioId });
            return resourse.delete().$promise;
        }
        // #endregion

        //#region Carve Outs
        getCarveOuts = function () {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/carveouts');
            return resourse.query().$promise;
        }

        getCarveOut = function (carveOutId) {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/analytics/carveout/:id', { id: carveOutId });
            return resourse.query().$promise;
        }

        createCarveOut = function (carveOut) {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/carveout');
            return resourse.set(carveOut).$promise;
        }

        deleteCarveOut = function (carveOutId) {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/carveout/:id', { id: carveOutId });
            return resourse.delete().$promise;
        }
            //#endregion
    }
    (function () {
        angular.module("admin.analytics")
            .service("analyticsGatewaySvc", AnalyticsGatewayService);

        AnalyticsGatewayService.$inject = ["$resource", "gatewaySvc", "$q"];

    })();
}
