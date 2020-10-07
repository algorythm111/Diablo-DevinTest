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

        getCarveOut = function (carveOutId: number) {
            var resourse = this.gatewaySvc.createResourceWithParams('/EM/analytics/carveout/:id', { id: carveOutId });
            return resourse.query().$promise;
        }

        createCarveOut = function (carveOut: IManagementCarveOutSecurity) {
            var resourse = this.gatewaySvc.createResource('/EM/api/analytics/carveout');
            return resourse.set(carveOut).$promise;
        }

        deleteCarveOut = function (carveOutId: number) {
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
