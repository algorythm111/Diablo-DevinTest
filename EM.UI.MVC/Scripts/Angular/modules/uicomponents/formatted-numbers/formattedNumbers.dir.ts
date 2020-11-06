namespace uic {
  class FormattedNumbersDirective implements ng.IDirective {

    scope = {
      valueType: '@',
      precision: '@'
    };
    require = 'ngModel';

    //#region Ctor
    public static readonly $inject = ['$filter', '$localStorage', 'formattedNumbersFactory'];

    constructor(
      private $filter: ng.IFilterFunction,
      private $localStorage: LocalStorageService,
      private formattedNumbersFactory: FormattedNumbersFactory
    ) { }
    //#endregion

    //#region Methods: Public
    @bind
    link(scope: ng.IScope, element: JQLite, attrs: ng.IAttributes, modelCtrl: ng.INgModelController) {
      modelCtrl.$parsers.push(
        formattedInput => this.parse(formattedInput, attrs, modelCtrl)
      );
      modelCtrl.$formatters.push(
        input => this.format(input, attrs)
      );
    }
    //#endregion

    //#region Methods : Private
    private parse(formattedInput: string, attrs: ng.IAttributes, modelCtrl: ng.INgModelController) {
      const result = this.formattedNumbersFactory.getParser(
        formattedInput,
        attrs
      ).parse();

      if (result.validationKey) {
        modelCtrl.$setValidity(result.validationKey, result.isValid);
      }

      if (result.isValid) {
        modelCtrl.$setViewValue(result.viewValue);
        modelCtrl.$setValidity('min', true);
        modelCtrl.$setValidity('max', true);
        modelCtrl.$setValidity('number', true);
      } else if (result.validationKey !== 'number') {
        modelCtrl.$setViewValue(result.viewValue);
        modelCtrl.$setValidity('number', true);
      } else {
        modelCtrl.$setViewValue(null);
      }
      modelCtrl.$render();
      return result.value;
    }

    private format(input: number, attrs: ng.IAttributes) {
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
        if (attrs['valueType'] === 'price' && !precision) {
          if (stringValue.split('.').length === 2 && Number(stringValue.split('.')[1]) !== 0) {
            viewValue = this.$filter('number')(numberValue);
          } else {
            viewValue = this.$filter('number')(numberValue, 2);
          }
        } else if (attrs['valueType'] === 'price' && precision) {
          const arr = stringValue.split('.');
          if (arr.length === 2) {
            if (arr[1].length < precision) {
              precision = Math.max(arr[1].length, 2);
            }
            viewValue = this.$filter('number')(numberValue, precision);
          } else {
            viewValue = this.$filter('number')(numberValue, 2);
          }
        } else if (attrs['valueType'] === 'shares' && angular.isUndefined(attrs['precision'])) {
          decimal = this.$localStorage.userProfileLocal.sharePrecision;
          viewValue = this.$filter('number')(numberValue, decimal);
        } else if (attrs['valueType'] === 'shares' && angular.isDefined(attrs['precision'])) {
          viewValue = this.$filter('number')(numberValue, precision);
        } else if (attrs['valueType'] === 'deus' && angular.isUndefined(attrs['precision'])) {
          decimal = this.$localStorage.userProfileLocal.deuPrecision;
          viewValue = this.$filter('number')(numberValue, decimal);
        } else if (attrs['valueType'] === 'deus' && angular.isDefined(attrs['precision'])) {
          viewValue = this.$filter('number')(numberValue, precision);
        } else {
          viewValue = this.$filter('number')(numberValue);
        }
        return viewValue;
      } else if (input === 0 && attrs['valueType'] === 'deus') {
        numberValue = 0;
        if (angular.isDefined(attrs['precision'])) {
          precision = Number(attrs['precision']);
        }
        if (attrs['valueType'] === 'deus' && angular.isUndefined(attrs['precision'])) {
          decimal = this.$localStorage.userProfileLocal.deuPrecision;
          viewValue = this.$filter('number')(numberValue, decimal);
        } else if (attrs['valueType'] === 'deus' && angular.isDefined(attrs['precision'])) {
          viewValue = this.$filter('number')(numberValue, precision);
        } else {
          viewValue = input;
        }
        return viewValue;
      } else if (input === 0 && attrs['valueType'] === 'shares') {
        numberValue = 0;
        if (angular.isDefined(attrs['precision'])) {
          precision = Number(attrs['precision']);
          viewValue = this.$filter('number')(numberValue, precision);
        } else if (angular.isUndefined(attrs['precision'])) {
          decimal = this.$localStorage.userProfileLocal.sharePrecision;
          viewValue = this.$filter('number')(numberValue, decimal);
        } else {
          viewValue = input;
        }
        return viewValue;
      }
      else {
        return input;
      }
    }
    //#endregion
  }

  (function () {

    function directiveFactory(
      $filter: ng.IFilterFunction,
      $localStorage: LocalStorageService,
      formattedNumbersFactory: FormattedNumbersFactory
    ) {
      const directive = new FormattedNumbersDirective($filter, $localStorage, formattedNumbersFactory);
      return directive;
    }

    directiveFactory.$inject = FormattedNumbersDirective.$inject;

    angular.module('uic').directive('formattedNumbers', directiveFactory);

  })();
}
