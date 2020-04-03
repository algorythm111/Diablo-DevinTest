"use strict";
(function () {
    angular.module('devops.auditTable', ["tokenmgmt",
        "gateway",
        "ngResource",
        'ngAnimate',
        'treasure-overlay-spinner',
        'ui.router',
        'account',
        'ngAria',
        'util',
        "checklist-model",
        "jcs-autoValidate",
        "uic",
        "userprofile",
        "nvd3"
    ]);
    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("devops.auditTable"), ["devops.auditTable"]);
    });
})();
//# sourceMappingURL=devops.audittable.module.js.map