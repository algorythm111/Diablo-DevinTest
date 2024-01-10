(() => {

    angular.module('uic').directive('integer', dirFn).run([
        'defaultErrorMessageResolver',
        (defaultErrorMessageResolver) => {
            defaultErrorMessageResolver.getErrorMessages().then((errorMessages) => {
                errorMessages['integer'] = 'Please enter a valid integer.';
            });
        }
    ]);;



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
                    // consider empty models to be valid
                    return ctrl.$isEmpty(viewValue) || INTEGER_REGEXP.test(viewValue);
                };
            }
        };
    }

})();