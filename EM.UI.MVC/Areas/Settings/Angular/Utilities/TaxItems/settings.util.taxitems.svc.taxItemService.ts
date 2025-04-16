class TaxItemsSvc {

    public isInitialized = { intialized: false };

    static readonly $inject = ["taxItemsGatewaySvc", "$localStorage"];

    constructor(private readonly taxItemsGatewaySvc: TaxItemsGatewaySvc,
                private readonly $localStorage: LocalStorageService) {
    }

    public enableRetirementEligibilityRule = this.$localStorage.userProfileLocal.enableRetirementEligibilityRule;

    getTaxItems = () => {
        var getTaxItemsPromise = this.taxItemsGatewaySvc.getTaxItems();
        return getTaxItemsPromise;
    }

    getTaxItemDetails = (taxItemId: number) => {
        return this.taxItemsGatewaySvc.getTaxItem(taxItemId);
    }

    createTaxItem = (taxItem: TaxItem) => {
        return this.taxItemsGatewaySvc.createTaxItem(taxItem);
    }

    updateTaxItem = (taxItem: TaxItem) => {
        return this.taxItemsGatewaySvc.updateTaxItem(taxItem);
    }

    deleteTaxItem = (taxItemid: number) => {
        return this.taxItemsGatewaySvc.deleteTaxItem(taxItemid);
    }

    getTaxItemTransactions = () => {
        return this.taxItemsGatewaySvc.getTaxItemTransactions();
    }

    saveTaxItemTransactions = (taxItemTransactions) => {
        return this.taxItemsGatewaySvc.saveTaxItemTransactions(taxItemTransactions);
    }

    getLookUpCategoryValues = (categoryId: number, searchText?: string, limit?: number, exclude?: number[]) => {
        return this.taxItemsGatewaySvc.getLookUpCategoryValues(categoryId, searchText, limit, exclude);
    }

    getIsFeatureEnabled = (featureCode) => {
        var getPromise = this.taxItemsGatewaySvc.getIsFeatureEnabled(featureCode);
        return getPromise;
    }
}

angular.module('settings.util').service('taxItemsSvc', TaxItemsSvc);
