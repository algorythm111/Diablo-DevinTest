namespace uic {

    class TelInputDirective implements ng.IDirective {
        public restrict = 'A'; // 'A' - only matches attribute name
        public require = 'ngModel';
        public link;

        public static $inject = ['$window'];

        public static get Instance() {
            return ($window) => new TelInputDirective($window);
        }

        constructor(private $window: ng.IWindowService) {
            this.intlTelInputUtils = this.$window.intlTelInputUtils;
            this.link = this._link.bind(this);

            if (!this.intlTelInputUtils) {
                throw Error("Missing IntlTelInputUtils lib.");
            }
        }

        private intlTelInputUtils: any;

        private _link(scope: ng.IScope, element: any, attr: ng.IAttributes, ctrl: ng.IController) {

            element.intlTelInput({
                autoFormat: true,
                initialCountry: 'us'
            });

            // Validation
            ctrl.$validators.telInput = (value) => {
                if (!value && !element[0].value.length) {
                    return true; // do not validate empty numbers
                }
                return element.intlTelInput('isValidNumber');
            };

            // Input to model
            ctrl.$parsers.push((value: string) => {
                return element.intlTelInput('getNumber');
            });

            // Model to input
            ctrl.$formatters.push((value: string) => {
                if (value) {
                    element.intlTelInput('setNumber', value);
                    var selectedCountryData = element.intlTelInput('getSelectedCountryData');
                    return this.intlTelInputUtils.formatNumberByType(value, selectedCountryData.iso2, this.intlTelInputUtils.numberFormat.NATIONAL);
                }
            });

            // Handle country change
            angular.element(this.$window).on('country-change', () => {
                var number = element.intlTelInput('getNumber');
                ctrl.$setViewValue(number);
            });
        }
    }

    angular.module('uic').directive('telInput', TelInputDirective.Instance).run([
        'defaultErrorMessageResolver',
        function (defaultErrorMessageResolver) {
            defaultErrorMessageResolver.getErrorMessages().then(function (errorMessages) {
                errorMessages['telInput'] = 'Please provide valid US or international phone number';
            });
        }
    ]);
}
