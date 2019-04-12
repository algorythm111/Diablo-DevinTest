(function () {

    angular.module('admin.esppNotifications',
    ["tokenmgmt"
        , "gateway"
        , "ngResource"
        , 'ngAnimate'
        , 'treasure-overlay-spinner'
        , 'ui.router'
        , 'ui.bootstrap'
        , 'ngStorage'
        , 'account'
        , 'ngAria'
        , 'util'
        , "checklist-model"
        , "jcs-autoValidate"
        , "uic"
        , "userprofile"
        , "angular-confirm"
        , 'ngSanitize'
        , 'ngCsv'
    ]);
    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("admin.esppNotifications"), ["admin.esppNotifications"]);
    });

})();