(function () {
    angular.module("settings.esppparticipantportal", ["tokenmgmt"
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
        angular.bootstrap(document.getElementById("settings.esppparticipantportal"), ["settings.esppparticipantportal"]);
    });
})();