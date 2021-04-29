angular.module('uic')
    .directive('telInput', ['$window', '$parse',
        function ($window, $parse) {
            return {
                restrict: 'A',
                require: 'ngModel',
                link: function (scope, elm: any, attr, ctrl) {

                    // bad directive usage.
                    if ((!!attr.type && (attr.type !== 'text' && attr.type !== 'tel')) || elm[0].tagName !== 'INPUT') {
                        return;
                    }

                    const options = {
                        autoFormat: true,
                        initialCountry: 'us'
                    };

                    elm.intlTelInput(options);

                    // Set Selected Country Data.
                    function setSelectedCountryData(model) {
                        var getter = $parse(model);
                        var setter = getter.assign;
                        setter(scope, elm.intlTelInput('getSelectedCountryData'));
                    }

                    // Handle Country Changes.
                    function handleCountryChange() {
                        setSelectedCountryData(attr.selectedCountry);
                    }

                    // Country Change cleanup.
                    function cleanUp() {
                        angular.element($window).off('countrychange', handleCountryChange);
                    }

                    // Selected Country Data.
                    if (attr.selectedCountry) {
                        setSelectedCountryData(attr.selectedCountry);
                        angular.element($window).on('countrychange', handleCountryChange);
                        scope.$on('$destroy', cleanUp);
                    }

                    // Validation.
                    ctrl.$validators.ngIntlTelInput = function (value) {
                        // if phone number is deleted / empty do not run phone number validation
                        if (value || elm[0].value.length > 0) {
                            return elm.intlTelInput('isValidNumber');
                        } else {
                            return true;
                        }
                    };

                    // Set model value to valid, formatted version.
                    ctrl.$parsers.push(function (value) {
                        return elm.intlTelInput('getNumber');
                    });

                    // Set input value to model value and trigger evaluation.
                    ctrl.$formatters.push(function (value) {
                        if (value) {
                            elm.intlTelInput('setNumber', value);
                        }
                    });
                }
            };
        }]);