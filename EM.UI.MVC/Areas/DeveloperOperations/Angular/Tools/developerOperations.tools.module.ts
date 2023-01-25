(() => {
    angular.module("devops.tools",
        [
            "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner", 
            "ui.router", "ui.bootstrap", "ngStorage", "account", "ngAria", "util", 
            "checklist-model", "jcs-autoValidate", "uic", "userprofile", "angular-confirm"
        ]
    );

    $(() => {
        angular.bootstrap(document.getElementById("devops.tools"), ["devops.tools"]);
    });
})();
