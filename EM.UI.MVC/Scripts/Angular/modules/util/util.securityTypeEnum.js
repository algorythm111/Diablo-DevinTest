(function() {
    angular.module("util").factory("securityTypeEnum", securityTypeEnum);

    function securityTypeEnum() {
        return {
            CommonStock: 12,
            ConvertibleDebt: 184,
            PreferredStockConvertible: 13,
            PreferredStockNonConvertible: 500,
            Safe: 185
        };
    }
})();
