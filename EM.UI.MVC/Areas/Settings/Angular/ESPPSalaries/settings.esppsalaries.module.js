(function () {
    angular.module("settings.esppSalaries",
        [
            "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner", 
            "ui.router", "ui.bootstrap", "ngStorage", "account", "ngAria", "util",
            "checklist-model", "jcs-autoValidate", "uic", "ui.grid.edit", "ui.grid.validate",
            "ui.grid.cellNav", "angular-confirm"
        ]);

    $(function() {
        angular.bootstrap(document.getElementById("settings.esppSalaries"), ["settings.esppSalaries"]);
    });
})();
