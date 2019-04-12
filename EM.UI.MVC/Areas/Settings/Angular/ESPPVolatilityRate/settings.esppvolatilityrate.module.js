(function () {
    angular.module("settings.esppvolatilityrate", ["tokenmgmt"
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
        , "ui.grid.edit"
        , "ui.grid.validate"
        , "ui.grid.cellNav"
    ]);
    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("settings.esppvolatilityrate"), ["settings.esppvolatilityrate"]);
    });
})();