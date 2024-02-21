namespace Settings.Util.RetirementEligibility {
    export const retirementEligibilityModule = angular.module("settings.util.retirementeligibility",
        [
            "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner", "ui.router",
            "ui.bootstrap", "ngStorage", "account", "ngAria", "util", "checklist-model", "jcs-autoValidate",
            "uic", "userprofile", "angular-confirm"
        ]
    );

    $(() => {
        angular.bootstrap(document.getElementById("settings.util.retirementeligibility"), ["settings.util.retirementeligibility"])
    });
}

