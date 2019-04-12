(function() {
    angular.module("admin.esppOfferingPeriods",
    [
        "tokenmgmt", "gateway", "ngResource", 'ngAnimate', 'treasure-overlay-spinner', 'ui.router', "ui.bootstrap",
        'ngStorage',
        'account', 'ngAria', 'util', "checklist-model", "jcs-autoValidate", "uic", "ui.grid.edit", "ui.grid.validate", "ui.grid.pagination",
        "ui.grid.cellNav"
    ]);

    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("admin.esppOfferingPeriods"), ["admin.esppOfferingPeriods"]);
    });
})();