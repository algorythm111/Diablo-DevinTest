(function () {

    angular.module('admin.grants',
        [
            "tokenmgmt",
            "gateway",
            "ngResource",
            'ngAnimate',
            'treasure-overlay-spinner',
            'ui.router',
            'account',
            'ngAria',
            'util',
            "checklist-model",
            "jcs-autoValidate",
            "uic",
            "userprofile",
            "admin.documentManagement.listDirectives"
        ]).run([
            'defaultErrorMessageResolver',
            function (defaultErrorMessageResolver) {
                defaultErrorMessageResolver.getErrorMessages().then(function (errorMessages) {
                    errorMessages['expenseToDateCannotBeNegative'] = 'Expense To Date cannot be negative.';
                    errorMessages['ceExpenseToDateCannotBeNegative'] = 'Common Equivalent Expense To Date cannot be negative.';
                    errorMessages['fairValueCannotBeNegative'] = 'Fair Value cannot be negative.';
                    errorMessages['forfeiturePercentageCannotBeNegative'] = 'Forfeiture Percentage cannot be negative.';
                });
            }]);

    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("admin.grants"), ["admin.grants"]);
    });

})();