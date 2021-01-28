(function () {

    angular.module('admin.grants',
    ["tokenmgmt"
        , "gateway"
        , "ngResource"
        , 'ngAnimate'
        , 'treasure-overlay-spinner'
        , 'ui.router'
        , 'account'
        , 'ngAria'
        , 'util'
        , "checklist-model"
        , "jcs-autoValidate"
        , "uic"
        , "userprofile"
        , "admin.documentManagement"
    ]);
    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("admin.grants"), ["admin.grants"]);
    });

})();