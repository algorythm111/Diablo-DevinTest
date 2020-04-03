"use strict";
(function () {
    angular.module('devops.schemaProperties', ["tokenmgmt",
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
        angular.bootstrap(document.getElementById("devops.schemaProperties"), ["devops.schemaProperties"]);
    });
})();
//# sourceMappingURL=devops.schemaproperties.module.js.map