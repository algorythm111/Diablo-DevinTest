namespace settings.bulkAccountingUpdate {
    export const bulkAccountingModule = angular.module("settings.bulkAccountingUpdate",
        [
            "tokenmgmt",
            "gateway",
            "ngResource",
            "ngAnimate",
            "treasure-overlay-spinner",
            "ui.router",
            "account",
            "ngAria",
            "util",
            "checklist-model",
            "jcs-autoValidate",
            "uic",
            "userprofile"
        ]
    );

    $(() => {
        angular.bootstrap(document.getElementById("settings.bulkAccountingUpdate"), ["settings.bulkAccountingUpdate"]);
    });
}
