namespace uic {
  export class FormattedNumbersParser implements types.IFormattedNumbersParser {

    public result: types.IFormattedNumbersParserResult;

    private get attrPrecision() {
      return this.attrs['precision'];
    }

    private get attrMin() {
      return parseFloat(this.attrs['min']);
    }

    private get attrMax() {
      return parseFloat(this.attrs['max']);
    }

    private get stringInputNoCommas() {
      const negative = this.formattedInput[0] === '-'
      const stringInputNoCommas = this.formattedInput
        .toString()
        .split('.')
        .map(x => x.replace(/\D+/g, ''))
        .map((x, i, a) => i + 1 === a.length && a.length > 1 ? `.${x}` : x)
        .join('');
      return (negative && this.negativeAllowed) 
        ? `-${stringInputNoCommas}`
        : stringInputNoCommas;
    }

    private get decNumber() {
      return this.stringInputNoCommas && parseFloat(this.stringInputNoCommas);
    }

    private get numberParts() {
      return this.stringInputNoCommas && this.stringInputNoCommas.split('.') || [];
    }

    private get negativeAllowed() {
      return angular.isDefined(this.attrMin) && this.attrMin < 0;
    }

    constructor(
      private $filter: ng.IFilterFunction,
      private formattedInput: string,
      private attrs: ng.IAttributes
    ) {
      this.result = {
        value: formattedInput,
        isValid: true
      }
    }

    parse(): types.IFormattedNumbersParserResult {
      if (this.formattedInput && this.formattedInput.slice(-1) !== '.' && this.formattedInput !== '-') {

        const valueBeforeDot = this.numberParts[0];
        const valueAfterDot = this.numberParts[1];
        const precision = valueAfterDot ? Math.min(valueAfterDot.length, this.attrPrecision) : null;
        let numberValue = this.decNumber && Number(valueBeforeDot);
        
        if (isNaN(numberValue) || isNaN(this.decNumber)) {
          this.result.isValid = false;
          this.result.validationKey = 'number';
        }
        if (angular.isDefined(this.attrs['min']) && this.decNumber < this.attrMin) {
          this.result.isValid = false;
          this.result.validationKey = 'min';
        } else if (angular.isDefined(this.attrs['min']) &&  this.decNumber > this.attrMax) {
          this.result.isValid = false;
          this.result.validationKey = 'max';
        }
  
        if (this.result.validationKey !== 'number') {
          let viewValue;
          if (valueAfterDot) {
            viewValue = this.$filter('number')(`${numberValue}.${valueAfterDot}`, precision).toString();
          } else {
            viewValue = this.$filter('number')(numberValue);
          }
          numberValue = Number(viewValue.split(',').join(''));
          this.result.viewValue = viewValue;
        }
        this.result.value = numberValue;
      } else {
        this.result.viewValue = this.formattedInput;
        this.result.value = this.formattedInput;
      }
      return this.result;
    }
  }
}