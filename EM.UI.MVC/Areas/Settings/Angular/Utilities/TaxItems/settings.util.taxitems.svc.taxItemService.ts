class TaxItemsSvc {

    public isInitialized = { intialized: false };

    static readonly $inject = ["taxItemsGatewaySvc", "$localStorage"];

    constructor(
        private readonly taxItemsGatewaySvc: TaxItemsGatewaySvc,
        private readonly $localStorage: LocalStorageService,
    ) {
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
        // Transform the taxItemTransactions to strip out unnecessary properties to reduce payload size
        const model = taxItemTransactions.map((transaction) => ({
            transactionTypeCode: transaction.transactionTypeCode,
            taxItems: transaction.taxItems.map((taxItem) => ({ id: taxItem.id })),
        }));
        return this.taxItemsGatewaySvc.saveTaxItemTransactions(model);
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
