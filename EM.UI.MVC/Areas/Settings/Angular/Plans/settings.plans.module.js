(function() {
    angular.module("settings.plans",
        [
            "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner",
            "ui.router", "ui.bootstrap", "ngStorage", "account", "ngAria", "util",
            "checklist-model", "jcs-autoValidate", "uic", "angular-confirm"
        ]
    );

    $(function() {
        angular.bootstrap(document.getElementById("settings.plans"), ["settings.plans"]);
    });
})();
