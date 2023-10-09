"use strict";
(function () {
    'user strict';
    window.angular.module("admin.transactions").factory("exerciseStatusEnum", exerciseStatusEnum);
    function exerciseStatusEnum() {
        return {
            modeled: 'Modeled',
            elected: 'Elected',
            transacted: 'Transacted',
            settled: 'Settled',
            final: 'Final',
            cancelled: 'Cancelled',
            pending: 'Pending'
        };
    }
    ;
})();
//# sourceMappingURL=admin.transactions.exerciseStatusEnum.js.map