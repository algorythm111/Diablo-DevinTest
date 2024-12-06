class LookupGatewaySvc {

    static readonly $inject = [
        "gatewaySvc",
    ];

    constructor(
        private readonly gatewaySvc: GatewayService,
    ) {
    }

    getlookupCategories = () => {
        var promise = this.gatewaySvc.createResource('/EM/api/lookup/categories');
        return promise.query().$promise as IPromise<any>;
    };

    getlookupListByCategoryId = (lookupCategoryId) => {
        var promise = this.gatewaySvc.createResourceWithParams("/em/api/lookup/category/:id", { id: lookupCategoryId });
        return promise.query().$promise as IPromise<any>;
    }

    getLookupByCategoryId = (lookupValueId: number) => {
        var lookupDetailsPromise = this.gatewaySvc
            .createResourceWithParams('/EM/api/lookup/detail/:id', { id: lookupValueId });
        return lookupDetailsPromise.query().$promise as IPromise<any>;
    };

    getOptions = () => {
        var getOptionsResource = this.gatewaySvc.createResource('/EM/api/lookup/options');
        return getOptionsResource.query().$promise as IPromise<any>;
    };

    saveLookupChanges = (lookupValue) => {
        var saveResource = this.gatewaySvc.createResource('/EM/api/lookup/detail');
        return saveResource.set(lookupValue).$promise as IPromise<any>;
    };

    saveAllLookupChanges = (lookup) => {
        var saveResource = this.gatewaySvc.createResource('/EM/api/lookup/details');
        return saveResource.set(lookup).$promise as IPromise<any>;
    };

    deleteLookupValues = (lookupCatId: number, lookupValueIds: number[]) => {
        var resource = this.gatewaySvc.createResourceWithParams('/EM/api/lookup/category/:id/delete', { id: lookupCatId });
        return resource.set(lookupValueIds).$promise as IPromise<any>;
    };


    deleteAllLookupChanges = (lookupId: number) => {
        var deleteLookupResource = this.gatewaySvc
            .createResourceWithParams('/EM/api/lookup/details/:id', { id: lookupId }, false);
        return deleteLookupResource.delete().$promise as IPromise<any>;
    };

    getExchangeRatesPromise = () => {
        var exchangeRatesResource = this.gatewaySvc.createResource('/EM/api/lookup/rates');
        return exchangeRatesResource.query().$promise as IPromise<any>;
    };

    //me.getExchangeRateDetailsPromise = function (datestring) {
    //    var exchangeRateDetailsResource = this.gatewaySvc.createResourceWithParams('/EM/api/lookup/rates/detail/:date', { date: datestring });
    //    return exchangeRateDetailsResource.query().$promise;
    //    return null;
    //};

    getExchangeRateDetailsPromise = (date) => {
        var exchangeRateDetailsResource = this.gatewaySvc.createResourceWithParams('/EM/api/lookup/rates/detail/:date', { date: date });
        return exchangeRateDetailsResource.query().$promise as IPromise<any>;
        //return null;
    };

    getExchangeRateOptions = () => {
        var getExchangeRateOptionsResource = this.gatewaySvc.createResource('/EM/api/lookup/rates/options');
        return getExchangeRateOptionsResource.query().$promise as IPromise<any>;
    }

    saveExchangeRateChanges = (dto) => {
        var saveResource = this.gatewaySvc.createResource('/EM/api/lookup/rates/details');
        return saveResource.set(dto).$promise as IPromise<any>;
    };

};

angular.module("settings.util").service("lookupGatewaySvc", LookupGatewaySvc);
