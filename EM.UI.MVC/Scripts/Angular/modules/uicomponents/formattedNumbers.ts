(function () {
  angular.module('uic').directive('formattedNumbers', directiveFn);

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
            const stringInputNoCommas = formattedInput.toString().replace(/\s+/g, '').split(',').join('');
            const numberParts = stringInputNoCommas.split('.');
            const valueBeforeDot = numberParts[0];
            const valueAfterDot = numberParts[1];
            const precision = valueAfterDot ? Math.min(valueAfterDot.length, attrs['precision']) : null;
            let numberValue = Number(valueBeforeDot);
            let isValid = true;
            let validationKey = '';
            if (isNaN(numberValue) || isNaN(parseFloat(stringInputNoCommas))) {
              isValid = false;
              validationKey = 'number';
            }
            if (attrs['min'] && parseFloat(stringInputNoCommas) < parseFloat(attrs['min'])) {
              isValid = false;
              validationKey = 'min';
            } else if (attrs['max'] && parseFloat(stringInputNoCommas) > parseFloat(attrs['max'])) {
              isValid = false;
              validationKey = 'max';
            }
            modelCtrl.$setValidity(validationKey, isValid);
            if (isValid) {
              let viewValue;
              if (valueAfterDot) {
                // viewValue = ($filter('number')(numberValue)).toString() + '.' + valueAfterDot;
                viewValue = $filter('number')(`${numberValue}.${valueAfterDot}`, precision).toString();
              } else {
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
          } else {
            return formattedInput;
          }
        });
        modelCtrl.$formatters.push(function (input) {
          let stringValue = null;
          let numberValue = null;
          let viewValue = null;
          let precision = null;
          let decimal = null;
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
              } else {
                viewValue = $filter('number')(numberValue, 2);
              }
            } else if (attrs['valuetype'] === 'price' && precision) {
              const arr = stringValue.split('.');
              if (arr.length === 2) {
                if (arr[1].length < precision) {
                  precision = Math.max(arr[1].length, 2);
                }
                viewValue = $filter('number')(numberValue, precision);
              } else {
                viewValue = $filter('number')(numberValue, 2);
              }
            } else if (attrs['valuetype'] === 'shares' && angular.isUndefined(attrs['precision'])) {
              decimal = $localStorage.userProfileLocal.sharePrecision;
              viewValue = $filter('number')(numberValue, decimal);
            } else if (attrs['valuetype'] === 'shares' && angular.isDefined(attrs['precision'])) {
              viewValue = $filter('number')(numberValue, precision);
            } else if (attrs['valuetype'] === 'deus' && angular.isUndefined(attrs['precision'])) {
              decimal = $localStorage.userProfileLocal.deuPrecision;
              viewValue = $filter('number')(numberValue, decimal);
            } else if (attrs['valuetype'] === 'deus' && angular.isDefined(attrs['precision'])) {
              viewValue = $filter('number')(numberValue, precision);
            } else {
              viewValue = $filter('number')(numberValue);
            }
            //// remove trailing zeroes
            //const lengthOfMantissa = stringValue.split('.')[1].length;
            //if (lengthOfMantissa > 2 && ('0'.repeat(lengthOfMantissa - 2) === stringValue.split('.').subStr(2, stringValue.split('.')))) { }
            return viewValue;
          } else if (input === 0 && attrs['valuetype'] === 'deus') {
            numberValue = 0;
            if (angular.isDefined(attrs['precision'])) {
              precision = Number(attrs['precision']);
            }
            if (attrs['valuetype'] === 'deus' && angular.isUndefined(attrs['precision'])) {
              decimal = $localStorage.userProfileLocal.deuPrecision;
              viewValue = $filter('number')(numberValue, decimal);
            } else if (attrs['valuetype'] === 'deus' && angular.isDefined(attrs['precision'])) {
              viewValue = $filter('number')(numberValue, precision);
            } else {
              viewValue = input;
            }
            return viewValue;
          } else if (input === 0 && attrs['valuetype'] === 'shares') {
            numberValue = 0;
            if (angular.isDefined(attrs['precision'])) {
              precision = Number(attrs['precision']);
              viewValue = $filter('number')(numberValue, precision);
            } else if (angular.isUndefined(attrs['precision'])) {
              decimal = $localStorage.userProfileLocal.sharePrecision;
              viewValue = $filter('number')(numberValue, decimal);
            } else {
              viewValue = input;
            }
            return viewValue;
          }
          else {
            return input;
          }
        });
      }
    }
  }
})();
