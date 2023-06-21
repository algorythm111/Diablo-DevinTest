(function() {
    angular.module("settings.util", 
        [
            "tokenmgmt",
            "gateway",
            "ngResource",
            "ngAnimate",
            "treasure-overlay-spinner",
            "ui.router",
            "ui.bootstrap",
            "ngStorage",
            "account",
            "ngAria",
            "util",
            "checklist-model",
            "jcs-autoValidate",
            "navigation",
            "userprofile",
            "angular-confirm"
        ]
    );

    $(function ()  {
        angular.bootstrap(document.getElementById("settings.util"), ["settings.util"]);
    });
})();
