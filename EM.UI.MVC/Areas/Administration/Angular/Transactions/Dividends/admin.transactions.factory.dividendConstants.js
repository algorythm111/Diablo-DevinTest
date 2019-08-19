(function () {
    'user strict';
    window.angular.module("admin.transactions").factory("divConstants", fn);
    function fn() {
        return {
            enableCashAccruedFeatureName: 'ENABLE_CASH_ACCRUED',
            enableCashAccruedFeatureValue: 'OFF',
            type: {
                dividend: 'Dividend',
                dividendEquivalent: 'DividendEquivalent'
            },
            paymentMethod: {
                stock: 'Stock',
                cashAccrued: 'Cash Accrued',
                cashPayout: 'Cash Payout',
                cash: 'Cash'
            },
            frequencies: [
                { id: "0", value: "", sortOrder: 1 },
                { id: "1", value: "Annually", sortOrder: 2 },
                { id: "12", value: "Monthly", sortOrder: 3 },
                { id: "4", value: "Quarterly", sortOrder: 4 },
                { id: "2", value: "Semi-Annually", sortOrder: 5 }
            ],
            accrualDays: [360, 365]
        };
    };
})();