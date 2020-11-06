namespace uic {

  export class FormattedNumbersFactory implements types.IFormattedNumbersFactory {

    static $inject = ['$filter', '$localStorage'];
  
    constructor(
      private $filter: ng.IFilterFunction,
      private $localStorage: LocalStorageService,
    ) {}

    getParser(formattedInput: string, attrs: ng.IAttributes): types.IFormattedNumbersParser {
      const parser = new FormattedNumbersParser(this.$filter, formattedInput, attrs);
      return parser;
    }

    getFormatter(input: number, attrs: ng.IAttributes): types.IFormattedNumbersFormatter {
      const formatter = new FormattedNumbersFormatter(
        this.$filter,
        this.$localStorage,
        input,
        attrs
      );
      return formatter;
    };

  }

  (function() {
    angular.module('uic')
    .service('formattedNumbersFactory', FormattedNumbersFactory);
  })();

}
