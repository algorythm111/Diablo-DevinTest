namespace admin.analytics {

    export class AnalyticsGatewayService {

        constructor(
            private $resource,
            private gatewaySvc,
            private $q
        ) {}

        // #region Outcome Scenarios
        getOutcomeScenarios() {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenarios');
            return resourse.query().$promise;
        }
        getOutcomeScenario(scenarioId: number) {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/outcomeScenarios', { id: scenarioId });
            return resourse.query().$promise;
        }
        createOutcomeScenario(outcomeScenario: OutcomeScenario) {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenarios');
            return resourse.set(outcomeScenario).$promise;
        }
        updateOutcomeScenario(outcomeScenario: OutcomeScenario, scenarioId: number) {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenarios', { id: scenarioId });
            return resourse.set(outcomeScenario).$promise;
        }
        deleteOutcomeScenario(scenarioId: number) {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/outcomeScenarios', { id: scenarioId });
            return resourse.delete().$promise;
        }
        // #endregion

        //#region Carve Outs
        getCarveOuts() {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/carveouts');
            return resourse.query().$promise;
        }

        getCarveOut(carveOutId) {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/analytics/carveout/:id', { id: carveOutId });
            return resourse.query().$promise;
        }

        createCarveOut(carveOut) {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/carveout');
            return resourse.set(carveOut).$promise;
        }

        deleteCarveOut(carveOutId) {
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
