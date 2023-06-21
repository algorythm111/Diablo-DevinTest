namespace admin.participants {
    export const participantsModule = angular.module("admin.participants",
        [
            "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner",
            "ui.router", "ui.bootstrap", "ngStorage", "account", "ngAria", "util",
            "checklist-model", "jcs-autoValidate", "uic", "userprofile", "ui.grid.edit",
            "angular-confirm", "ui.utils.masks", "admin.documentManagement.listDirectives"
        ]
    );

    $(() => {
        angular.bootstrap(document.getElementById("admin.participants"), ["admin.participants"]);
    });
}
