"use strict";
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
            appliesTo: {
                grant: 'Grant',
                security: 'Security'
            },
            paymentMethod: {
                stock: 'Stock',
                cashAccrued: 'Cash Accrued',
                cashPayout: 'Cash Payout',
                cash: 'Cash'
            },
            awardOrSecurityType: {
                iso: 'ISO',
                nqso: 'NQSO',
                pnq: 'PNQ',
                csar: 'CSAR',
                ssar: 'SSAR',
                rsa: 'RSA',
                rsu: 'RSU',
                rsp: 'RSP',
                crsu: 'CRSU',
                pss: 'PSS',
                psu: 'PSU',
                cpsu: 'CPSU'
            },
            frequencies: [
                { id: "1", value: "Annually", sortOrder: 1 },
                { id: "12", value: "Monthly", sortOrder: 2 },
                { id: "4", value: "Quarterly", sortOrder: 3 },
                { id: "2", value: "Semi-Annually", sortOrder: 4 }
            ],
            accrualDays: [360, 365]
        };
    }
    ;
})();
//# sourceMappingURL=admin.transactions.factory.dividendConstants.js.map