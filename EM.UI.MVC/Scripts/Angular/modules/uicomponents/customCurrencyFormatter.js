(function () {

    angular.module("uic").filter("customCurrencyFormatter", customCurrencyFormatter);
    customCurrencyFormatter.$inject = ["$filter", "$locale"];
    function customCurrencyFormatter($filter, $locale) {
        return function (amt, currencySymbol, fractionSize) {
            var currency = $filter("currency");
            var formats = $locale.NUMBER_FORMATS;

            if (!currencySymbol) {
                currencySymbol = formats.CURRENCY_SYM;
            }

            var amount = (amt == null) ? amt : currency(amt, currencySymbol, fractionSize);

            if (amount && amount.indexOf("-") >= 0) amount = amount.replace("-", "(") + ")";

            return amount;

        };
    };

})();