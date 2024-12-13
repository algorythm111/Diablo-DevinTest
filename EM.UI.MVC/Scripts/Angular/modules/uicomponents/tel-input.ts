namespace uic {

    class TelInputDirective implements ng.IDirective {
        public restrict = 'A'; // 'A' - only matches attribute name
        public require = 'ngModel';

        constructor() {
            if (!window.intlTelInputUtils) {
                throw Error("Missing IntlTelInputUtils lib.");
            }
        }

        link = (scope: ng.IScope, element: any /*JQLite*/, attr: ng.IAttributes, ctrl: ng.IController) => {

            element.intlTelInput({
                autoFormat: true,
                preferredCountries: ['us'],
            });

            // prevent autocomplete as there's no safe, cross-browser event we can react to, so it can
            // easily put the plugin in an inconsistent state e.g. the wrong flag selected for the
            // autocompleted number, which on submit could mean wrong number is saved (esp in nationalMode)
            element.attr("autocomplete", Math.random().toString(36).substring(2));

            // do not allow setting focus to country flag when disabled (e.g. by pressing TAB key)
            scope.$watch(() => attr["disabled"], (newValue: boolean, oldValue: boolean, scope) => {
                element.parent().find('.selected-flag').attr('tabindex', newValue ? -1 : 0);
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
                    return window.intlTelInputUtils.formatNumberByType(value, selectedCountryData.iso2, window.intlTelInputUtils.numberFormat.NATIONAL);
                }
            });

            // Handle country change
            angular.element(window).on('country-change', () => {
                var number = element.intlTelInput('getNumber');
                ctrl.$setViewValue(number);
            });

            // unlink
            scope.$on('$destroy', (event) => {
                element[0].parentElement.remove();
            });
        }
    }

    angular.module('uic').directive('telInput', () => new TelInputDirective()).run([
        'defaultErrorMessageResolver', (defaultErrorMessageResolver) => {
            defaultErrorMessageResolver.getErrorMessages().then((errorMessages) => {
                errorMessages['telInput'] = 'Please provide valid US or international phone number';
            });
        }
    ]);
}
