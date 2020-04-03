"use strict";
(function () {
    angular.module('devops.companyInformation', ["tokenmgmt",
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
        angular.bootstrap(document.getElementById("devops.companyInformation"), ["devops.companyInformation"]);
    });
})();
//# sourceMappingURL=devops.companyinformation.module.js.map