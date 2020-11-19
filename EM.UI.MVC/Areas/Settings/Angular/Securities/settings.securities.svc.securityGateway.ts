namespace settings.securities {

    export class SecurityGatewaySvc {

        /** Injection notation needed for proper minification */
        public static $inject = [
            "gatewaySvc",
            "$q",
            "seedCapitalGateway",
            "roleEnum"
        ];

        constructor(
            private gatewaySvc: GatewayService,
            private $q: IQService,
            private seedCapitalGateway: SeedCapitalGateway,
            private roleEnum: RoleEnum
        ) {

        }

        /**
         * Returns a promise that, when resolved, contains a combined array of all security
         * objects for the current company (common, preferred, convertible debt, SAFE, etc.)
         */
        public getAllSecuritiesListPromise(roleId: number): IPromise<ISecurity[]> {
            // Get non-seed capital security types only if current role is ESPP Plan Admin or ESPP accounting admin
            if ((typeof roleId === "number" && roleId === this.roleEnum.ESPP_Plan_Admin) || (typeof roleId === "number" && roleId === this.roleEnum.ESPP_ACCOUNTING_ADMIN)) {
                return this.getSecurityListPromise();
            }

            var deferred: angular.IDeferred<ISecurity[]> = this.$q.defer();

            var promises = [
                this.getSecurityListPromise(),
                this.getProposedSecurityListPromise(),
                this.seedCapitalGateway.getSeedCapitalList(),
                this.seedCapitalGateway.getProposedSeedCapitalList(),
            ];

            this.$q.all(promises)
                .then(metaResult => {
                    var result = [];

                    metaResult.forEach(group => {
                        group.forEach(security => {
                            result.push(security);
                        });
                    });

                    deferred.resolve(result);
                });

            return deferred.promise;
        };

        public getSecurityOptions() {
            var getSecurityOptions = this.gatewaySvc.createResource('/EM/api/securities/securityoptions');
            var deferredValue: angular.IDeferred<ISecurtiyOptions> = this.$q.defer();
            var actualPromise = getSecurityOptions.query().$promise;
            actualPromise.then(result => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        public getSecurityListPromise(): IPromise<ISecurity[]> {
            var securityListResource = this.gatewaySvc.createResource('/EM/api/securities');
            var deferredValue = this.$q.defer() as angular.IDeferred<ISecurity[]>;
            var actualPromise = securityListResource.query().$promise;
            actualPromise.then(result => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        public getProposedSecurityListPromise(): IPromise<ISecurity[]> {
            var securityListResource = this.gatewaySvc.createResource('/EM/api/securities/proposed'); // TODO cahnge URL
            var deferredValue = this.$q.defer() as angular.IDeferred<ISecurity[]>;
            var actualPromise = securityListResource.query().$promise;
            actualPromise.then(result => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        public getSecurityDetailsPromise(securityId: number): IPromise<any> {
            var securityDetailsPromise = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id', { id: securityId });
            return securityDetailsPromise.query().$promise;
        };
        
        public getProposedSecurityDetailsPromise(securityId: number): IPromise<any> {
            var promise = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/proposed/:id', { id: securityId });
            return promise.query().$promise;
        };

        public getBlackoutPeriods(securityId: number) {
            var securityDetailsPromise = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/blackoutperiods', { id: securityId });
            return securityDetailsPromise.query().$promise;
        };

        public deleteBlackoutPeriod(securityId: number, periodId: number) {
            var securityDetailsPromise = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/blackouts/:pid', { id: securityId, pid: periodId });
            return securityDetailsPromise.delete().$promise;
        };

        public getBlackoutPeriodDetails(securityId: number, periodId: number) {
            var securityDetailsPromise = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/blackouts/:pid', { id: securityId, pid: periodId });
            return securityDetailsPromise.query().$promise;
        };

        public createBlackoutPeriod(blackout, securityId: number) {
            var securityDetailsPromise = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/blackouts/:id', { id: securityId });
            return securityDetailsPromise.set(blackout).$promise;
        };

        public updateSecurity(security: ISecurity) {
            var updateSecurityResource = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id', { id: security.id }, false);
            return updateSecurityResource.update(security).$promise;
        };

        public createSecurity(security: ISecurity) {
            var createSecurityResource = this.gatewaySvc.createResource('/EM/api/securities/detail');
            return createSecurityResource.set(security).$promise;
        };

        public deleteSecurity(securityId: number) {
            const path = '/EM/api/securities/:id';
            const params = { id: securityId };
            var resource = this.gatewaySvc.createResourceWithParams(path, params, false);
            return resource.delete().$promise;
        }

        public deleteProposedSecurity(securityId: number) {
            const path = '/EM/api/securities/proposed/:id';
            const params = { id: securityId };
            var resource = this.gatewaySvc.createResourceWithParams(path, params, false);
            return resource.delete().$promise;
        }

        public saveStockSplits(securityId: number, splits) {
            var updateResource = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/stocksplits', { id: securityId });
            return updateResource.update(splits).$promise;
        };

        public getSecurityMarketPrices(securityId: number, page, pageSize: number, filters, sort) {
            var getMarketPricesPromise = this.gatewaySvc
                .createResourceWithParams('/EM/api/securities/detail/:id/marketprices',
                    {
                        id: securityId,
                        page: page,
                        pageSize: pageSize,
                        filters: filters,
                        sort: sort
                    });
            return getMarketPricesPromise.query().$promise;
        };

        public createSecurityMarketPrice(securityId: number, price) {
            var createSecurityMarketPricePromise = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/marketprices', { id: securityId });
            return createSecurityMarketPricePromise.set(price).$promise;
        };

        public updateSecurityMarketPrice(securityId: number, price) {
            var updateSecurityMarketPricePromise = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/marketprices', { id: securityId });
            return updateSecurityMarketPricePromise.update(price).$promise;
        };

        public deleteSecurityMarketPrice(securityId: number, priceDate) {
            var deleteSecurityMarketPricePromise = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/marketprices', { id: securityId, priceDate: priceDate });
            return deleteSecurityMarketPricePromise.delete().$promise;
        };

        public getStockSplits(securityId: number) {
            var getResource = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/stocksplits', { id: securityId });
            return getResource.query().$promise;
        };
    }

    (function () {
        angular.module("settings.securities")
            .service("securityGatewaySvc", SecurityGatewaySvc);
    })();
}
