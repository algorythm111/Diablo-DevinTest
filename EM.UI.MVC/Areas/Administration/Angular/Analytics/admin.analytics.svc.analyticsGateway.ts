namespace admin.analytics {

    export interface IAnalyticsGatewayService {
        getOutcomeScenarios: () => ng.IPromise<any>;

        getCarveOuts: () => ng.IPromise<IManagementCarveOut[]>;
        getCarveOut: (carveOutId: number) => ng.IPromise<IManagementCarveOut>;
        createCarveOut: (carveOut: IManagementCarveOutSecurity) => ng.IPromise<ISaveResult>;
        deleteCarveOut: (carveOutId: number) => ng.IPromise<ISaveResult>;
    }

    export class AnalyticsGatewayService implements IAnalyticsGatewayService {

        constructor(
            private $resource: ng.resource.IResourceService,
            private gatewaySvc,
            private $q: IQService,
        ) { }

        // #region Outcome Scenarios
        getOutcomeScenarios() {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenario');
            return resourse.query().$promise;
        }
        getOutcomeScenario(scenarioId: number) {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/outcomeScenario', { id: scenarioId });
            return resourse.query().$promise;
        }
        createOutcomeScenario(outcomeScenario: OutcomeScenario) {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenario');
            return resourse.set(outcomeScenario).$promise;
        }
        updateOutcomeScenario(outcomeScenario: OutcomeScenario, scenarioId: number) {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenario', { id: scenarioId });
            return resourse.set(outcomeScenario).$promise;
        }
        deleteOutcomeScenario(scenarioId: number) {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/outcomeScenario', { id: scenarioId });
            return resourse.delete().$promise;
        }
        // #endregion

        //#region Carve Outs
        getCarveOuts() {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/carveouts');
            return resourse.query().$promise;
        }

        getCarveOut(carveOutId: number) {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/analytics/carveout/:id', { id: carveOutId });
            return resourse.query().$promise;
        }

        createCarveOut(carveOut: IManagementCarveOutSecurity) {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/carveout');
            return resourse.set(carveOut).$promise;
        }

        deleteCarveOut(carveOutId: number)) {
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
