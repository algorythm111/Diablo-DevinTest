namespace admin.analytics {

    export class AnalyticsGatewayService {

        static readonly $inject = [
            '$resource',
            'gatewaySvc',
            '$q'
        ];

        constructor(
            private $resource: ng.resource.IResourceService,
            private gatewaySvc: GatewayService,
            private $q: IQService,
        ) { }

        //#region Common
        getParticipants(pageSize: number, pageNum: number, asOfDate: Date, filters: any): ng.IPromise<DataResponse<EquityHolder>> {
            const parsedDate = asOfDate.toJSON().slice(0, 10);
            const participantListResource = this.gatewaySvc.createResourceWithParams('/em/api/equityholders', { asOfDate: parsedDate, page: pageNum, pageSize: pageSize, filters: filters });
            const deferredValue = this.$q.defer();
            const actualPromise = participantListResource.query().$promise;
            actualPromise.then(result => deferredValue.resolve(result as EquityHolder));
            return deferredValue.promise as ng.IPromise<DataResponse<EquityHolder>>;
        }

        getPPTOptions() {
            var getOptionsResource = this.gatewaySvc.createResource('/EM/api/equityholder/options');
            return getOptionsResource.query().$promise;
        }

        getProposedSecurities(): ng.IPromise<{ data: settings.securities.ISecurity[] }> {
            var resource = this.gatewaySvc.createResource('/EM/api/securities');
            return resource.query().$promise;
        }

        //#endregion

        // #region Outcome Scenarios
        getOutcomeScenarios(): ng.IPromise<DataResponse<OutcomeScenario[]>> {
            const resource = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenario');
            return resource.query().$promise;
        }

        getOutcomeScenario(scenarioId: number): ng.IPromise<DataResponse<OutcomeScenario>> {
            const resource = this.gatewaySvc.createResource(`/EM/api/analytics/outcomeScenario/${scenarioId}`);
            return resource.query().$promise;
        }

        createOutcomeScenario(outcomeScenario: OutcomeScenario): ng.IPromise<util.interfaces.ISaveResult> {
            const resource = this.gatewaySvc.createResource('/EM/api/analytics/outcomeScenario');
            return resource.set(outcomeScenario).$promise;
        }

        updateOutcomeScenario(outcomeScenario: OutcomeScenario, scenarioId: number): ng.IPromise<util.interfaces.ISaveResult> {
            const resource = this.gatewaySvc.createResourceWithParams(`/EM/api/analytics/outcomeScenario/${scenarioId}`, null);
            return resource.update(outcomeScenario).$promise;
        }

        deleteOutcomeScenario(ids: number[]): ng.IPromise<util.interfaces.ISaveResult> {
            const deferredValue = this.$q.defer<ISaveResult>();
            const prom = this.gatewaySvc.createDeleteWithBody(`/EM/api/analytics/outcomeScenario`, ids);
            prom.then(res => deferredValue.resolve(res))
              .catch(error => {
                  console.error(error);
                  deferredValue.resolve({
                      successful: false,
                      errors: [error]
                  } as ISaveResult);
              });
            return deferredValue.promise;
        }

        getOutcomeScenarioOptions(): ng.IPromise<{ data: OutcomeScenarioOptions }> {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/outcomescenario/options');
            return resource.query().$promise;
        }

        // #endregion

        //#region Carve Outs
        getCarveOuts(): ng.IPromise<PaginatedDataResponse<IManagementCarveOut>> {
            const resource = this.gatewaySvc.createResource('/EM/api/analytics/carveouts');
            return resource.query().$promise;
        }

        getCarveOut(carveOutId: number): ng.IPromise<DataResponse<IManagementCarveOut>> {
            const resource = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/carveout/:id', { id: carveOutId });
            return resource.query().$promise;
        }

        createCarveOut(carveOut: IManagementCarveOut): ng.IPromise<util.interfaces.ISaveResult> {
            const resource = this.gatewaySvc.createResource('/EM/api/analytics/carveout');
            return resource.set(carveOut).$promise;
        }

        updateCarveOut(carveOutId: number, carveOut: IManagementCarveOut): ng.IPromise<util.interfaces.ISaveResult> {
            const resource = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/carveout/:id', { id: carveOutId });
            return resource.update(carveOut).$promise;
        }

        deleteCarveOut(carveOutId: number): ng.IPromise<ISaveResult> {
            const resource = this.gatewaySvc.createResourceWithParams('/EM/api/analytics/carveout/:id', { id: carveOutId });
            return resource.delete().$promise;
        }

        hasCarveOutManagement(): ng.IPromise<any> {
            const resource = this.gatewaySvc.createResource('/EM/api/analytics/carveoutallocations/hasCarveOutManagement');
            return resource.query().$promise;
        }
        //#endregion

        // #region  Carve-Out Allocation
        getCarveOutsForAllocation(): ng.IPromise<PaginatedDataResponse<IManagementCarveOut>> {
            const resource = this.gatewaySvc.createResource('/EM/api/analytics/carveoutallocations/carveouts');
            return resource.query().$promise;
        }
        getCarveOutAllocations(): ng.IPromise<PaginatedDataResponse<CarveOutAllocation>> {
            const resource = this.gatewaySvc.createResource('/EM/api/analytics/carveoutallocations');
            return resource.query().$promise;
        }
        getCarveOutAllocation(id: number): ng.IPromise<DataResponse<CarveOutAllocation>> {
            const resource = this.gatewaySvc.createResource(`/EM/api/analytics/carveoutallocations/${id}`);
            return resource.query().$promise;
        }
        createCarveOutAllocations(allocations: Array<CarveOutAllocation>): ng.IPromise<util.interfaces.ISaveResult> {
            const resource = this.gatewaySvc.createResource('/EM/api/analytics/carveoutallocations');
            return resource.set(allocations).$promise;
        }
        updateCarveOutAllocation(id: number, allocation: CarveOutAllocation): ng.IPromise<util.interfaces.ISaveResult> {
            const resource = this.gatewaySvc.createResourceWithParams(`/EM/api/analytics/carveoutallocations/${id}`, null);
            return resource.update(allocation).$promise;
        }
        validateCarveOutAllocations(allocations: Array<CarveOutAllocation>): ng.IPromise<util.interfaces.IValidationResult> {
            const resource = this.gatewaySvc.createResource('/EM/api/analytics/carveoutallocations/validate');
            return resource.set(allocations).$promise;
        }
        deleteCarveOutAllocation(ids: number[]): ng.IPromise<util.interfaces.ISaveResult> {
            const deferredValue = this.$q.defer<ISaveResult>();
            const prom = this.gatewaySvc.createDeleteWithBody(`/EM/api/analytics/carveoutallocations`, ids);
            prom.then(res => deferredValue.resolve(res))
            .catch(error => {
                console.error(error);
                deferredValue.resolve({
                    successful: false,
                    errors: [error]
                } as ISaveResult);
            })
            return deferredValue.promise;
        }
        // #endregion

        //#region Waterfall Analysis
        getWaterfallAnalysisOptions(): ng.IPromise<{ data: WaterfallAnalysOptions }> {
            var resource = this.gatewaySvc.createResource('/EM/api/analytics/waterfallanalysisoptions');
            return resource.query().$promise;
        }
        //#endregion
    }
    (function () {
        angular.module('admin.analytics')
            .service('analyticsGatewaySvc', AnalyticsGatewayService);

    })();
}
