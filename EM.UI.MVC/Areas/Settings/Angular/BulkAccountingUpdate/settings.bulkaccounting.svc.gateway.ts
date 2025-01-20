namespace settings.bulkAccountingUpdate {
   export class BulkAccountingGateway {
       private readonly bulkAccountingUrl: string = '/em/api/awardList';
       private readonly experienceGroup: string = '/em/api/experienceGroupList';

        static readonly $inject = [
            "gatewaySvc",
            "$q"
        ];

        constructor(
            private readonly gatewaySvc: GatewayService,
            private readonly $q: IQService
        ) {
        }

        public getAllGrantsList(pageSize, grantsLoaded, awardsLoaded, asOfDate, filters, sort, loadAll) {
            const grantListResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl, {
                pageSize: pageSize, grantsLoaded: grantsLoaded, awardsLoaded: awardsLoaded,
                asOfDate: asOfDate, filters: filters, sort: sort, loadAll: loadAll
            });
            return grantListResource.query().$promise;
            //const deferredValue = this.$q.defer();
            //const actualPromise = grantListResource.query().$promise;
            //actualPromise.then((result) => {
            //    deferredValue.resolve(result);
            //});
            //return deferredValue.promise;
        }

        getExperienceGroup() {
            const experienceGroupResource = this.gatewaySvc.createResource(this.experienceGroup);
            //const deferredValue = this.$q.defer();
            //const actualPromise = experienceGroupResource.query().$promise;
            //actualPromise.then((result) => {
            //    deferredValue.resolve(result);
            //});
            return experienceGroupResource.query().$promise;
        }

        propToArray(data) {
            return this.gatewaySvc.propToArray(data);
        }
    }
    angular.module('settings.bulkAccountingUpdate')
        .service('bulkAccountingGateway', BulkAccountingGateway);

    //(() => {
    //    angular.module('settings.bulkAccountingUpdate').service('bulkAccountingGateway', BulkAccountingGateway);
    //})();
}
