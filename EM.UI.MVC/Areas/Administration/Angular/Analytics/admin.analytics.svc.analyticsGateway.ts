namespace admin.analytics {

    export class AnalyticsGatewayService {

        constructor(
            private $resource: ng.resource.IResourceService,
            private gatewaySvc,
            private $q: IQService,
        ) { }

        // #region Outcome Scenarios
        getOutcomeScenarios(): ng.IPromise<OutcomeScenario[]> {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenario');
            return resource.query().$promise;
        }

        getOutcomeScenario(scenarioId: number): ng.IPromise<{data: OutcomeScenario}> {
            var resource = this.gatewaySvc.createResourceWithParams(`/EM/api/analytics/outcomeScenario/${scenarioId}`);
            return resource.query().$promise;
        }

        createOutcomeScenario(outcomeScenario: OutcomeScenario): ng.IPromise<util.interfaces.ISaveResult> {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenario');
            return resource.set(outcomeScenario).$promise;
        }

        updateOutcomeScenario(outcomeScenario: OutcomeScenario, scenarioId: number): ng.IPromise<util.interfaces.ISaveResult> {
            var resource = this.gatewaySvc.createResourceWithParams(`/EM/api/analytics/outcomeScenario/${scenarioId}`);
            return resource.update(outcomeScenario).$promise;
        }

        deleteOutcomeScenario(scenarioId: number): ng.IPromise<util.interfaces.ISaveResult> {
            var resource = this.gatewaySvc.createResourceWithParams(`/EM/api/analytics/outcomeScenario/${scenarioId}`);
            return resource.delete().$promise;
        }
        // #endregion

        //#region Carve Outs
        getCarveOuts(): ng.IPromise<IManagementCarveOut[]> {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/carveouts');
            return resource.query().$promise;
        }

        getCarveOut(carveOutId: number): ng.IPromise<IManagementCarveOutSecurity> {
            var resource = this.gatewaySvc.createResourceWithParams('/EM/analytics/carveout/:id', { id: carveOutId });
            return resource.query().$promise;
        }

        createCarveOut(carveOut: IManagementCarveOutSecurity): ng.IPromise<util.interfaces.ISaveResult> {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/carveout');
            return resource.set(carveOut).$promise;
        }

        deleteCarveOut(carveOutId: number): ng.IPromise<ISaveResult> {
            var resource = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/carveout/:id', { id: carveOutId });
            return resource.delete().$promise;
        }
        //#endregion

        //#region Waterfall Analysis
        getWaterfallAnalysisOptions(): ng.IPromise<{ data: WaterfallanalysOptions }> {
            var resource = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/waterfallanalysisoptions');
            return resource.query().$promise;
        }
        //#endregion
    }
    (function () {
        angular.module("admin.analytics")
            .service("analyticsGatewaySvc", AnalyticsGatewayService);

        AnalyticsGatewayService.$inject = ["$resource", "gatewaySvc", "$q"];

    })();
}
