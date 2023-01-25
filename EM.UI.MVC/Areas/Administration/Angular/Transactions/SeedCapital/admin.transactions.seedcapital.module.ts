module admin.transactions {
    export const seedCapitalTransactionsModule = angular.module("admin.transactions.seedcapital",
        [
            "ngAnimate",
            "ngAria",
            "ngResource",
            "ngStorage",
            "account",
            "angular-confirm",
            "checklist-model",
            "gateway",
            "jcs-autoValidate",
            "tokenmgmt",
            "treasure-overlay-spinner",
            "ui.bootstrap",
            "ui.router",
            "uic",
            "userprofile",
            "util"
        ]
    );

    $(() => {
        angular.bootstrap(document.getElementById("admin.transactions.seedcapital"), 
            ["admin.transactions.seedcapital"]);
    });
}
