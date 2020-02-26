"use strict";
(function () {
    angular.module("dashboard", ["tokenmgmt",
        "gateway",
        "ngResource",
        'ngAnimate',
        'treasure-overlay-spinner',
        'ui.router',
        "ui.bootstrap",
        'ngStorage',
        'account',
        'ngAria',
        'util',
        "checklist-model",
        "jcs-autoValidate",
        'ui.grid',
        "uic",
        'nvd3',
        'tour',
        'userprofile'
    ]);
    angular.element(document)
        .ready(function () {
        angular.bootstrap(document.getElementById("dashboad"), ["dashboard"]);
    });
})();
//# sourceMappingURL=dashboard.module.js.map