namespace Settings.InvestorFirms {
    export const investorFirmsModule = angular.module("settings.investorfirms",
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
            "uic",
            "userprofile"
        ]);

    $(() => {
        angular.bootstrap(document.getElementById("settings.investorfirms"),
            ["settings.investorfirms"]);
    });
}
