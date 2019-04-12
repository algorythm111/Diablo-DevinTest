(function() {
    angular.module("settings.accounting",
    ["tokenmgmt"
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
        , "ui.grid.exporter"
    ]);

    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("settings.accounting"), ["settings.accounting"]);
    });
})();
