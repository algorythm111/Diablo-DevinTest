(() => {

    angular.module("settings.securities").directive("isin", dirFn).run([
        'defaultErrorMessageResolver',
        (defaultErrorMessageResolver) => {
            defaultErrorMessageResolver.getErrorMessages().then((errorMessages) => {
                errorMessages['isin'] = 'This is not a valid International Securities Identification Number (ISIN).';
            });
        }
    ]);

    function dirFn() {
        const luhnCheck = (str: string) => {
            let num = "";
            for (let i = 0; i < str.length; i++) {
                const c = str[i];
                if (c >= '0' && c <= '9') num += parseInt(c);
                else if (c >= 'A' && c <= 'Z') num += c.charCodeAt(0) - 55;
                else return false;
            }
            const arr = [0, 2, 4, 6, 8, 1, 3, 5, 7, 9];
            const sum = num.split('').reduce((a, v, i) => a + parseInt(((i + num.length) % 2) ? v : arr[v]), 0);
            return sum % 10 == 0;
        };

        return {
            restrict: 'A',
            require: '?ngModel',
            link: (scope: ng.IScope, elm: ng.IAugmentedJQuery, attr: ng.IAttributes, ctrl: ng.INgModelController) => {
                if (!ctrl) return;

                const regexp = /[A-Z]{2}[0-9A-Z]{9}[0-9]/;

                ctrl.$validators.isin = (modelValue, viewValue) => {
                    return ctrl.$isEmpty(viewValue) || (regexp.test(viewValue) && luhnCheck(viewValue));
                };
            }
        };
    }

})();
