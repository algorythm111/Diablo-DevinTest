namespace settings.utils {

    export class FxRateGatewayService {

        static readonly $inject = ["gatewaySvc"];
        private fxRateUrl: string = '/em/api/currency/fxrate';

        constructor(private gatewaySvc: GatewayService) { }

        public getExchangeRate(page, pageSize, filters, sort): ng.IPromise<any> {
            let getExchangeRate = this.gatewaySvc.createResourceWithParams(this.fxRateUrl, { pageSize: pageSize, page: page, filters: filters, sort: sort });
            return getExchangeRate.query().$promise;
        }
        public deleteExchangeRate(rateIds) {
            let deleteSecurityMarketPricePromise = this.gatewaySvc.createResourceWithParams(this.fxRateUrl, { rateIds: rateIds });
            return deleteSecurityMarketPricePromise.delete().$promise;
        }
        public createExchangeRate(fxRate) {
            let createExchangeRatePromise = this.gatewaySvc.createResourceWithParams(this.fxRateUrl);
            return createExchangeRatePromise.set(fxRate).$promise;
        }
        public updateExchangeRate(fxRate) {
            let createExchangeRatePromise = this.gatewaySvc.createResourceWithParams(this.fxRateUrl);
            return createExchangeRatePromise.update(fxRate).$promise;
        }
    }

    (() => {
        angular.module('settings.util').service('fxRatesGateway', FxRateGatewayService);
    })();
}