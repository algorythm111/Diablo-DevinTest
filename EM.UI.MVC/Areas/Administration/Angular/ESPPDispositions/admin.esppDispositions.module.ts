namespace admin.espp {
    export const esppDispositionsModule = angular.module("admin.esppDispositions",
        [
            "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner", "ui.router",
            "ui.bootstrap", "ngStorage", "account", "ngAria", "util", "checklist-model", "jcs-autoValidate",
            "uic", "ui.grid.edit", "ui.grid.validate", "ui.grid.cellNav"
        ]);

    $(() => {
        angular.bootstrap(document.getElementById("admin.esppDispositions"), ["admin.esppDispositions"]);
    });
}
