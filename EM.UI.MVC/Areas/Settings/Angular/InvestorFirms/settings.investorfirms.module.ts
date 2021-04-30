namespace Settings {
    export namespace InvestorFirms {
        export const ModuleName = "settings.investorfirms";

        export const Module = angular.module(ModuleName,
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

        angular.element(document).ready(() => {
            angular.bootstrap(document.getElementById("settings.investorfirms") as HTMLDivElement,
                [ModuleName]);
        });
    }
}
