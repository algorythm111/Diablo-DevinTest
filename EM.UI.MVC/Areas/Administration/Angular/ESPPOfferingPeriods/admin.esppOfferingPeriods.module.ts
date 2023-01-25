namespace admin.espp {
    export const esppOfferingPeriodsModule = angular.module("admin.esppOfferingPeriods",
        [
            "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner",
            "ui.router", "ui.bootstrap", "ngStorage", "account", "ngAria", "util",
            "checklist-model", "jcs-autoValidate", "uic", "ui.grid.edit",
            "ui.grid.validate", "ui.grid.pagination", "ui.grid.cellNav"
        ]
    );

    $(() => {
        angular.bootstrap(document.getElementById("admin.esppOfferingPeriods"),
            ["admin.esppOfferingPeriods"]);
    });
}
