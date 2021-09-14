(function () {

    angular.module('admin.transactions',
        [
            "tokenmgmt"
            , "gateway"
            , "ngResource"
            , 'ngAnimate'
            , 'treasure-overlay-spinner'
            , 'ui.router'
            , "ui.bootstrap"
            , 'ngStorage'
            , 'account'
            , 'ngAria'
            , 'util'
            , "checklist-model"
            , "jcs-autoValidate"
            , "uic"
            , "userprofile"
            , "angular-confirm"
            , "admin.documentManagement.listDirectives"
        ]).run([
            'defaultErrorMessageResolver',
            function (defaultErrorMessageResolver) {
                defaultErrorMessageResolver.getErrorMessages().then(function (errorMessages) {
                    errorMessages['greaterThanZero'] = 'This value must be greater than zero';
                });
            }]);

    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("admin.transactions"), ["admin.transactions"]);
    });

})();