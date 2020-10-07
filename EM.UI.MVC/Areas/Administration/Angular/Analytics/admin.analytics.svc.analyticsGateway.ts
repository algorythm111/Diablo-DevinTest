namespace admin.analytics {

    export class AnalyticsGatewayService {

        constructor(
            private $resource: ng.resource.IResourceService,
            private gatewaySvc,
            private $q: IQService,
        ) { }

        // #region Outcome Scenarios
        getOutcomeScenarios(): ng.IPromise<OutcomeScenario[]> {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenario');
            return resourse.query().$promise;
        }

        getOutcomeScenario(scenarioId: number): ng.IPromise<OutcomeScenario> {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/outcomeScenario', { id: scenarioId });
            return resourse.query().$promise;
        }

        createOutcomeScenario(outcomeScenario: OutcomeScenario): ng.IPromise<util.interfaces.ISaveResult> {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenario');
            return resourse.set(outcomeScenario).$promise;
        }

        updateOutcomeScenario(outcomeScenario: OutcomeScenario, scenarioId: number): ng.IPromise<util.interfaces.ISaveResult> {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenario', { id: scenarioId });
            return resourse.set(outcomeScenario).$promise;
        }

        deleteOutcomeScenario(scenarioId: number): ng.IPromise<util.interfaces.ISaveResult> {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/outcomeScenario', { id: scenarioId });
            return resourse.delete().$promise;
        }
        // #endregion

        //#region Carve Outs
        getCarveOuts(): ng.IPromise<IManagementCarveOut[]> {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/carveouts');
            return resourse.query().$promise;
        }

        getCarveOut(carveOutId: number): ng.IPromise<IManagementCarveOutSecurity> {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/analytics/carveout/:id', { id: carveOutId });
            return resourse.query().$promise;
        }

        createCarveOut(carveOut: IManagementCarveOutSecurity): ng.IPromise<util.interfaces.ISaveResult> {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/carveout');
            return resourse.set(carveOut).$promise;
        }

        deleteCarveOut(carveOutId: number): ng.IPromise<ISaveResult> {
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
