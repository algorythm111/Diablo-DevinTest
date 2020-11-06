namespace uic {

  export class FormattedNumbersFactory implements types.IFormattedNumbersFactory {

    static $inject = ['$filter'];
  
    constructor(
      private $filter: ng.IFilterFunction
    ) {}

    getParser(
      formattedInput: string,
      attrs: ng.IAttributes
    ): types.IFormattedNumbersParser {
      return new FormattedNumbersParser(this.$filter, formattedInput, attrs);
    }

  }

  (function() {
    angular.module('uic')
    .service('formattedNumbersFactory', FormattedNumbersFactory);
  })();

}
