"use strict";
(function () {
    angular.module("settings.restrictions", [
        "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner",
        "ui.router", "ui.bootstrap", "ngStorage", "account", "ngAria", "util",
        "checklist-model", "jcs-autoValidate", "uic", "angular-confirm"
    ]);
    $(function () {
        angular.bootstrap(document.getElementById("settings.restrictions"), ["settings.restrictions"]);
    });
})();
//# sourceMappingURL=settings.restrictions.module.js.map