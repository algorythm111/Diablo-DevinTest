namespace uic {
  class FormattedNumbersDirective implements ng.IDirective {

    scope = {
      valueType: '@',
      precision: '@'
    };
    require = 'ngModel';

    //#region Ctor
    public static readonly $inject = ['formattedNumbersFactory'];

    constructor(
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
      const result = this.formattedNumbersFactory.getFormatter(input, attrs).format();
      return result;
    }
    //#endregion
  }

  (function () {

    function directiveFactory(
      formattedNumbersFactory: FormattedNumbersFactory
    ) {
      const directive = new FormattedNumbersDirective(formattedNumbersFactory);
      return directive;
    }

    directiveFactory.$inject = FormattedNumbersDirective.$inject;

    angular.module('uic').directive('formattedNumbers', directiveFactory);

  })();
}
