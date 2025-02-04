
class TaxItemsGatewaySvc {
    static readonly $inject = ["gatewaySvc"];
    constructor(private readonly gatewaySvc: GatewayService) {
    }

    getTaxItems = () => {
        return this.gatewaySvc.createResource('/EM/api/tax/items').query().$promise;
    }

    getTaxItem = (taxItemId: number) => {
        return this.gatewaySvc.createResourceWithParams('/EM/api/tax/items/:id/detail', { id: taxItemId }).query().$promise;
    }

    createTaxItem = (taxItem: TaxItem) => {
        return this.gatewaySvc.createResource('/EM/api/tax/items/detail').set(taxItem).$promise;
    }

    updateTaxItem = (taxItem: TaxItem) => {
        return this.gatewaySvc.createResourceWithParams('/EM/api/tax/items/:id/detail', { id: taxItem.id }).update(taxItem).$promise;
    }

    deleteTaxItem = (taxItemId: number) => {
        return this.gatewaySvc.createResourceWithParams('/EM/api/tax/items/:id', { id: taxItemId }).delete().$promise;
    }

    getTaxItemTransactions = () => {
        return this.gatewaySvc.createResource('/EM/api/tax/items/transactions').query().$promise;
    }

    saveTaxItemTransactions = (taxItemTransactions) => {
        return this.gatewaySvc.createResourceWithParams('/EM/api/tax/items/transactions').update(taxItemTransactions).$promise;
    }

    getLookUpCategoryValues = (categoryId: number, searchText?: string, limit?: number, exclude?: number[]) => {
        const p = { searchText: searchText, limit: limit, e: exclude };
        return this.gatewaySvc.createResourceWithParams('/EM/api/lookup/category/:id', { id: categoryId }).query(p).$promise;
    }

    getIsFeatureEnabled = (featureCode) => {
        var apiResource = this.gatewaySvc.createResourceWithParams(
            '/EM/api/featureflags/isfeatureenabled', { featureCode: featureCode }, false);
        var getPromise = apiResource.query().$promise;
        return getPromise;
    }
}

angular.module('settings.util').service('taxItemsGatewaySvc', TaxItemsGatewaySvc);
