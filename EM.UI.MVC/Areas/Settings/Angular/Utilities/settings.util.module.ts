(function() {
    angular.module("settings.util", 
        [
            "tokenmgmt",
            "gateway",
            "ngResource",
            "ngAnimate",
            "treasure-overlay-spinner",
            "ui.router",
            "ui.bootstrap",
            "ngStorage",
            "account",
            "ngAria",
            "util",
            "uic",
            "checklist-model",
            "jcs-autoValidate",
            "navigation",
            "userprofile",
            "angular-confirm",
            "ui.grid.edit",
            "ui.grid.validate",
            "ui.grid.cellNav",
            "ui.grid.exporter",
            "admin.status"
        ]
    );

    $(function ()  {
        angular.bootstrap(document.getElementById("settings.util"), ["settings.util"]);
    });
})();
