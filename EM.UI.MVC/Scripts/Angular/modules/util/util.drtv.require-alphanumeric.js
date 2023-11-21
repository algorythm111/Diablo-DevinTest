(function () {

    // TODO rename to require-alphanumeric / requireAlphanumeric
    angular.module('util').directive('alphanumValidation', function () {
        return {
            require: 'ngModel',
            link: function (scope, elem, attr, ngModel) {
                angular.autoValidate.errorMessages.default.defaultMsg = attr.errorMsg;

                var validator = function (value) {
                    if (/^[a-zA-Z0-9]*$/.test(value)) {
                        ngModel.$setValidity('alphanumeric', true);
                        return value;
                    } else {
                        ngModel.$setValidity('alphanumeric', false);
                        return undefined;
                    }
                };
                ngModel.$parsers.unshift(validator);
                ngModel.$formatters.unshift(validator);
            }
        };
    });
})();