(() => {

    angular.module('uic').directive('integer', dirFn).run([
        'defaultErrorMessageResolver',
        (defaultErrorMessageResolver) => {
            defaultErrorMessageResolver.getErrorMessages().then((errorMessages) => {
                errorMessages['integer'] = 'Please enter a valid integer.';
            });
        }
    ]);



    /**
     * The 'integer' directive validates whether the input is a valid integer. For example, 1.23 is an invalid value,
     * since it contains a fraction. Note that we validate the viewValue (the string value of the control), and not
     * the modelValue. This is because input[number] converts the viewValue to a number when running the $parsers.
     * 
     * @example
     * <input type="number" min="0" max="6" step="1" integer ng-model="ctrl.deuPrecision" />
     */
    function dirFn() {
        const INTEGER_REGEXP = /^-?\d+$/;

        return {
            restrict: 'A',
            require: '?ngModel',
            link: (scope: ng.IScope, elm: ng.IAugmentedJQuery, attr: ng.IAttributes, ctrl: ng.INgModelController) => {
                if (!ctrl) return;

                ctrl.$validators.integer = (modelValue, viewValue) => {
                    if (ctrl.$isEmpty(modelValue)) {
                        // consider empty models to be valid
                        return true;
                    }
                    return INTEGER_REGEXP.test(viewValue);
                };

                // parcer is needed so that invalid values do not sneak into the model
                ctrl.$parsers.push((viewValue) => {
                    if (ctrl.$isEmpty(viewValue)) {
                        return viewValue;
                    }

                    // Remove periods and 'e' characters
                    const filteredViewValue = Number(String(viewValue).replace(/\./g, '').replace(/e/g, ''));

                    // update the input field
                    ctrl.$setViewValue(filteredViewValue);
                    ctrl.$render();

                    if (INTEGER_REGEXP.test(filteredViewValue.toString(10))) {
                        // It's a valid integer, so update the model
                        return filteredViewValue;
                    } else {
                        // It's invalid, don't update the model
                        return undefined;
                    }
                });

                elm.on('keydown', function (event) {
                    if (event.key === '.' || event.key === 'e' || event.key === 'E') {
                        event.preventDefault();
                    }
                });
            }
        };
    }

})();