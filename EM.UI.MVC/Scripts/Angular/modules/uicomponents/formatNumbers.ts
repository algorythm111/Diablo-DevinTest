"use strict";
(function () {
    angular.module('uic').directive('formatNumbers', directiveFn);
    directiveFn.$inject = ['$filter', '$localStorage'];
    function directiveFn($filter, $localStorage) {
        return {
            scope: {
                valuetype: '@',
                precision: '@'
            },
            require: 'ngModel',
            link: function (scope, element, attrs, modelCtrl) {
                modelCtrl.$parsers.push(function (formattedInput) {
                    if (formattedInput && formattedInput.slice(-1) != '.') {
                        var stringInputNoCommas = formattedInput.toString().replace(/\s+/g, '').split(',').join('');
                        var numberParts = stringInputNoCommas.split('.');
                        var valueBeforeDot = numberParts[0];
                        var valueAfterDot = numberParts[1];
                        var numberValue = Number(valueBeforeDot);
                        var isValid = true;
                        var validationKey = '';                         
                        if (isNaN(numberValue) || isNaN(parseFloat(stringInputNoCommas))) {
                            isValid = false;
                            validationKey = 'number';
                        }
                        if (attrs['min'] && parseFloat(stringInputNoCommas) < parseFloat(attrs['min'])) {
                            isValid = false;
                            validationKey = 'min';
                        }
                        else if (attrs['max'] && parseFloat(stringInputNoCommas) > parseFloat(attrs['max'])) {
                            isValid = false;
                            validationKey = 'max';
                        }
                        modelCtrl.$setValidity(validationKey, isValid);
                        if (isValid) {
                            var viewValue = void 0;
                            if (valueAfterDot) {
                                var decimalprecision = null;
                                if (angular.isDefined(attrs['alloweddecimals'])) {
                                    decimalprecision = Number(attrs['alloweddecimals']);
                                }
                                if (decimalprecision > 0) { valueAfterDot = valueAfterDot.slice(0, decimalprecision); }
                                viewValue = ($filter('number')(numberValue)).toString() + '.' + valueAfterDot;
                            }
                            else {
                                viewValue = $filter('number')(numberValue);
                            }
                            numberValue = Number(viewValue.split(',').join(''));
                            modelCtrl.$setViewValue(viewValue);
                            modelCtrl.$setValidity('min', true);
                            modelCtrl.$setValidity('max', true);
                            modelCtrl.$setValidity('number', true);
                        }
                        modelCtrl.$render();
                        return numberValue;
                    }
                    else { 
                        if (formattedInput.toString() === '') {
                            modelCtrl.$setValidity('number', true);
                        }
                        return formattedInput;
                    }
                });
                modelCtrl.$formatters.push(function (input) {
                    var stringValue = null;
                    var numberValue = null;
                    var viewValue = null;
                    var precision = null;
                    var decimal = null;
                    if (input) {
                        stringValue = input.toString().split(',').join('');
                        numberValue = Number(stringValue);
                        viewValue = null;
                        precision = null;
                        if (angular.isDefined(attrs['precision'])) {
                            precision = Number(attrs['precision']);
                        }
                        if (attrs['valuetype'] === 'price' && !precision) {
                            if (stringValue.split('.').length === 2 && Number(stringValue.split('.')[1]) !== 0) {
                                viewValue = $filter('number')(numberValue);
                            }
                            else {
                                viewValue = $filter('number')(numberValue, 2);
                            }
                        }
                        else if (attrs['valuetype'] === 'price' && precision) {
                            var arr = stringValue.split('.');
                            if (arr.length === 2) {
                                if (arr[1].length < precision) {
                                    precision = Math.max(arr[1].length, 2);
                                }
                                viewValue = $filter('number')(numberValue, precision);
                            }
                            else {
                                viewValue = $filter('number')(numberValue, 2);
                            }
                        }
                        else if (attrs['valuetype'] === 'shares' && angular.isUndefined(attrs['precision'])) {
                            decimal = $localStorage.userProfileLocal.sharePrecision;
                            viewValue = $filter('number')(numberValue, decimal);
                        }
                        else if (attrs['valuetype'] === 'shares' && angular.isDefined(attrs['precision'])) {
                            viewValue = $filter('number')(numberValue, precision);
                        }
                        else if (attrs['valuetype'] === 'deus' && angular.isUndefined(attrs['precision'])) {
                            decimal = $localStorage.userProfileLocal.deuPrecision;
                            viewValue = $filter('number')(numberValue, decimal);
                        }
                        else if (attrs['valuetype'] === 'deus' && angular.isDefined(attrs['precision'])) {
                            viewValue = $filter('number')(numberValue, precision);
                        }
                        else {
                            viewValue = $filter('number')(numberValue);
                        }
                        //// remove trailing zeroes
                        //const lengthOfMantissa = stringValue.split('.')[1].length;
                        //if (lengthOfMantissa > 2 && ('0'.repeat(lengthOfMantissa - 2) === stringValue.split('.').subStr(2, stringValue.split('.')))) { }
                        return viewValue;
                    }
                    else if (input === 0 && attrs['valuetype'] === 'deus') {
                        numberValue = 0;
                        if (angular.isDefined(attrs['precision'])) {
                            precision = Number(attrs['precision']);
                        }
                        if (attrs['valuetype'] === 'deus' && angular.isUndefined(attrs['precision'])) {
                            decimal = $localStorage.userProfileLocal.deuPrecision;
                            viewValue = $filter('number')(numberValue, decimal);
                        }
                        else if (attrs['valuetype'] === 'deus' && angular.isDefined(attrs['precision'])) {
                            viewValue = $filter('number')(numberValue, precision);
                        }
                        else {
                            viewValue = input;
                        }
                        return viewValue;
                    }
                    else if (input === 0 && attrs['valuetype'] === 'shares') {
                        numberValue = 0;
                        if (angular.isDefined(attrs['precision'])) {
                            precision = Number(attrs['precision']);
                            viewValue = $filter('number')(numberValue, precision);
                        }
                        else if (angular.isUndefined(attrs['precision'])) {
                            decimal = $localStorage.userProfileLocal.sharePrecision;
                            viewValue = $filter('number')(numberValue, decimal);
                        }
                        else {
                            viewValue = input;
                        }
                        return viewValue;
                    }
                    else {
                        return input;
                    }
                });
            }
        };
    }
})();
//# sourceMappingURL=formatNumbers.js.map