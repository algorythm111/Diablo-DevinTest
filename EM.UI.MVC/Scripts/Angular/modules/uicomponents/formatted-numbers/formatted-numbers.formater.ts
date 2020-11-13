namespace uic {
  export class FormattedNumbersFormatter implements types.IFormattedNumbersFormatter {

    private get precision() {
      return this.attrs['precision'];
    }

    private get valueType() {
      return this.attrs['valueType'];
    }

    private get isPrice() {
      return this.valueType === 'price';
    }

    private get isShares() {
      return this.valueType === 'shares';
    }
  
    private get isDeus() {
      return this.valueType === 'deus';
    }

    constructor(
      private $filter: ng.IFilterFunction,
      private $localStorage: LocalStorageService,
      private input: number,
      private attrs: ng.IAttributes
    ) {  }

    format(): string | number {
      let stringValue = null;
      let numberValue = null;
      let viewValue = null;
      let precision = null;
      let decimal = null;
      if (this.input) {
        stringValue = this.input.toString().split(',').join('');
        numberValue = Number(stringValue);
        viewValue = null;
        precision = null;
        if (angular.isDefined(this.precision)) {
          precision = Number(this.precision);
        }
        if (this.isPrice && !precision) {
          if (stringValue.split('.').length === 2 && Number(stringValue.split('.')[1]) !== 0) {
            viewValue = this.$filter('number')(numberValue);
          } else {
            viewValue = this.$filter('number')(numberValue, 2);
          }
        } else if (this.isPrice && precision) {
          const arr = stringValue.split('.');
          if (arr.length === 2) {
            if (arr[1].length < precision) {
              precision = Math.max(arr[1].length, 2);
            }
            viewValue = this.$filter('number')(numberValue, precision);
          } else {
            viewValue = this.$filter('number')(numberValue, 2);
          }
        } else if (this.isShares && angular.isUndefined(this.precision)) {
          decimal = this.$localStorage.userProfileLocal.sharePrecision;
          viewValue = this.$filter('number')(numberValue, decimal);
        } else if (this.isShares && angular.isDefined(this.precision)) {
          viewValue = this.$filter('number')(numberValue, precision);
        } else if (this.isDeus && angular.isUndefined(this.precision)) {
          decimal = this.$localStorage.userProfileLocal.deuPrecision;
          viewValue = this.$filter('number')(numberValue, decimal);
        } else if (this.isDeus && angular.isDefined(this.precision)) {
          viewValue = this.$filter('number')(numberValue, precision);
        } else {
          viewValue = this.$filter('number')(numberValue);
        }
        return viewValue;
      } else if (this.input === 0 && this.isDeus) {
        numberValue = 0;
        if (angular.isDefined(this.precision)) {
          precision = Number(this.precision);
        }
        if (this.isDeus && angular.isUndefined(this.precision)) {
          decimal = this.$localStorage.userProfileLocal.deuPrecision;
          viewValue = this.$filter('number')(numberValue, decimal);
        } else if (this.isDeus && angular.isDefined(this.precision)) {
          viewValue = this.$filter('number')(numberValue, precision);
        } else {
          viewValue = this.input;
        }
        return viewValue;
      } else if (this.input === 0 && this.isShares) {
        numberValue = 0;
        if (angular.isDefined(this.precision)) {
          precision = Number(this.precision);
          viewValue = this.$filter('number')(numberValue, precision);
        } else if (angular.isUndefined(this.precision)) {
          decimal = this.$localStorage.userProfileLocal.sharePrecision;
          viewValue = this.$filter('number')(numberValue, decimal);
        } else {
          viewValue = this.input;
        }
        return viewValue;
      }
      else {
        return this.input;
      }
    }

  }
}
