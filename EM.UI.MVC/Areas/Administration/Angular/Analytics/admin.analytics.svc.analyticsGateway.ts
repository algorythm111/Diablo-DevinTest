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

        hasCarveOutManagement(): ng.IPromise<any> {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/carveoutallocations/hasCarveOutManagement');
            return resource.query().$promise;
        }
        //#endregion

        // #region  Carve-Out Allocation
        getCarveOutAllocations() {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/carveoutallocations');
            return resource.query().$promise;
        }
        getParticipants(pageSize: number, pageNum: number, asOfDate: Date, filters: any) {
            const parsedDate = asOfDate.toJSON().slice(0, 10);
            const participantListResource = this.gatewaySvc.createResourceWithParams('/em/api/equityholders', { asOfDate: parsedDate, page: pageNum, pageSize: pageSize, filters: filters });
            const deferredValue = this.$q.defer();
            const actualPromise = participantListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result); // not using .data as we want the metadata
            });
            return deferredValue.promise;
        }
        // #endregion
    }
    (function () {
        angular.module("admin.analytics")
            .service("analyticsGatewaySvc", AnalyticsGatewayService);

        AnalyticsGatewayService.$inject = ["$resource", "gatewaySvc", "$q"];

    })();
}
