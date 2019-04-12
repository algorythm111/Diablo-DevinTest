(function(){
    angular.module("settings.securities",
    ["tokenmgmt"
        , "gateway"
        , "ngResource"
        , "ngAnimate"
        , "treasure-overlay-spinner"
        , "ui.router"
        , "ui.bootstrap"
        , "ngStorage"
        , "account"
        , "ngAria"
        , "util"
        , "checklist-model"
        , "jcs-autoValidate"
        , "uic"
        , "ui.grid.edit"
        , "ui.grid.validate"
        , "angular-confirm"
    ]);
    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("settings.securities"), ["settings.securities"]);
    });
})();