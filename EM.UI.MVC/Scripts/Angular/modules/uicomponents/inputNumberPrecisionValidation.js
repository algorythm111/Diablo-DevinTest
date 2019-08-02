(function () {
    window.angular.module("uic").directive("inputNumberPrecisionValidation", dfn);

    function dfn() {
        return {
            restrict: 'A',
            require: 'ngModel',
            scope: {
                precision: "@"
            },
            link: function (scope, element, attr, ctrl) {
                if (attr && attr.type && attr.type === 'number') {
                    ctrl.$validators.inputNumberPrecisionValidationForbiddenValue = function (value) {
                        var decimals = 0;
                        if (scope.precision && !isNaN(scope.precision)) {
                            decimals = parseInt(scope.precision);
                        }
                        var reg = new RegExp(decimals === 0 ? '^\\d+$' : '^\\d+(?:\\.\\d{1,' + decimals + '})?$');

                        if (!value) {
                            return true;
                        }
                        var isValid = reg.test(value);
                        return isValid;
                    };
                }
            }
        };
    }
})();