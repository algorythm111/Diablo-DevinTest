namespace admin.analytics {

    export class AnalyticsGatewayService {

        static readonly $inject = [
            '$resource',
            'gatewaySvc',
            '$q'
        ];

        constructor(
            private $resource: ng.resource.IResourceService,
            private gatewaySvc,
            private $q: IQService,
        ) { }

        //#region Common
        getParticipants(pageSize: number, pageNum: number, asOfDate: Date, filters: any) {
            const parsedDate = asOfDate.toJSON().slice(0, 10);
            const participantListResource = this.gatewaySvc.createResourceWithParams('/em/api/equityholders', { asOfDate: parsedDate, page: pageNum, pageSize: pageSize, filters: filters });
            const deferredValue = this.$q.defer();
            const actualPromise = participantListResource.query().$promise;
            actualPromise.then(result => deferredValue.resolve(result));
            return deferredValue.promise;
        }
        //#endregion

        // #region Outcome Scenarios
        getOutcomeScenarios(): ng.IPromise<{data: OutcomeScenario[]}> {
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

        deleteOutcomeScenario(scenarioIds: number[]): ng.IPromise<util.interfaces.ISaveResult> {
            var resource = this.gatewaySvc.createResourceWithParams(`/EM/api/analytics/outcomeScenario?scenarioIds=${scenarioIds.join(',')}`);
            return resource.delete().$promise;
        }
        // #endregion

        //#region Carve Outs
        getCarveOuts(): ng.IPromise<IManagementCarveOut[]> {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/carveouts');
            return resource.query().$promise;
        }

        getCarveOut(carveOutId: number): ng.IPromise<IManagementCarveOut> {
            var resource = this.gatewaySvc.createResourceWithParams('/EM/analytics/carveout/:id', { id: carveOutId });
            return resource.query().$promise;
        }

        createCarveOut(carveOut: IManagementCarveOut): ng.IPromise<util.interfaces.ISaveResult> {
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
        getCarveOutsForAllocation(): ng.IPromise<{data: IManagementCarveOut[]}> {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/carveoutallocations/carveouts');
            return resource.query().$promise;
        }
        getCarveOutAllocations(): ng.IPromise<{data: CarveOutAllocation[]}> {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/carveoutallocations');
            return resource.query().$promise;
        }
        createCarveOutAllocations(allocations: Array<CarveOutAllocation>): ng.IPromise<util.interfaces.ISaveResult> {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/carveoutallocations');
            return resource.set(allocations).$promise;
        }
        validateCarveOutAllocations(allocations: Array<CarveOutAllocation>): ng.IPromise<util.interfaces.IValidationResult> {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/carveoutallocations/validate');
            return resource.set(allocations).$promise;
        }
        // #endregion

        getPPTOptions () {
            var getOptionsResource = this.gatewaySvc.createResource('/EM/api/equityholder/options');
            return getOptionsResource.query().$promise;
        }

        //#region Waterfall Analysis
        getWaterfallAnalysisOptions(): ng.IPromise<{ data: WaterfallanalysOptions }> {
            var resource = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/waterfallanalysisoptions');
            return resource.query().$promise;
        }
        //#endregion
    }
    (function () {
        angular.module('admin.analytics')
            .service('analyticsGatewaySvc', AnalyticsGatewayService);

    })();
}
