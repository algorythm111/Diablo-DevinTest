namespace settings.securities {

    /** SeedCapital Gateway service */
    export class SeedCapitalGateway {

        private apiUrlBase = "/em/api/seedcapital/";

        public static $inject = [
            "gatewaySvc",
            "$q",
        ];

        constructor(
            private gatewaySvc: GatewayService,
            private $q: IQService,
        ) {

        }

        public createConvertibleSecurity(seedCapital: ISeedCapital): IPromise<ISaveResult>{
            var resource = this.gatewaySvc.createResource(this.apiUrlBase + "detail");
            return resource.set(seedCapital).$promise;
        }

        public getSeedCapitalDetails(id: number): IPromise<any> {
            var resource = this.gatewaySvc.createResourceWithParams(this.apiUrlBase + "detail/:id", { id: id });
            return resource.query().$promise;
        }

        public getProposedSeedCapitalDetails(id: number): IPromise<any> {
            var resource = this.gatewaySvc.createResourceWithParams(this.apiUrlBase + "detail/proposed/:id", { id: id });
            return resource.query().$promise;
        }

        public getSeedCapitalList(): IPromise<ISeedCapital[]>{
            var deferred = this.$q.defer() as angular.IDeferred<ISeedCapital[]>;
            this.gatewaySvc.createResource(this.apiUrlBase).query().$promise
                .then(function (result) {
                    deferred.resolve(result.data);
                });
            return deferred.promise;
        }

        public getProposedSeedCapitalList(): IPromise<ISeedCapital[]> {
            var deferred = this.$q.defer() as angular.IDeferred<ISeedCapital[]>;
            var path = `${this.apiUrlBase}proposed`;
            this.gatewaySvc.createResource(path).query().$promise
                .then(function (result) {
                    deferred.resolve(result.data);
                });
            return deferred.promise;
        }

        public deleteSeedCapital(seedCapitalId: number) {
            const path = `${this.apiUrlBase}:id`;
            const params = { id: seedCapitalId };
            var resource = this.gatewaySvc.createResourceWithParams(path, params, false);
            return resource.delete().$promise;
        }

        public deleteProposedSeedCapital(seedCapitalId: number) {
            const path = `${this.apiUrlBase}proposed/:id`;
            const params = { id: seedCapitalId };
            var resource = this.gatewaySvc.createResourceWithParams(path, params, false);
            return resource.delete().$promise;
        }

        public convertProposedSeedCapital(securityId: number): IPromise<IConvertSeriesResult> {
            const path = `${this.apiUrlBase}convert/:id`;
            const params = { id: securityId };
            var resource = this.gatewaySvc.createResourceWithParams(path, params, false);
            return resource.update().$promise;
        }
    }

    (function () {
        angular.module("settings.securities")
            .service("seedCapitalGateway", SeedCapitalGateway);
    })();
}
