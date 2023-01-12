module uic {
    export const moduleName = "uic";
    export const modulePath = "/em/Scripts/Angular/modules/uicomponents";

    const modules = [
        "jcs-autoValidate",
        "ngAnimate",
        "treasure-overlay-spinner",
        "ui.grid",
        "ui.grid.selection",
        "ui.grid.moveColumns",
        "ui.grid.edit",
        "ngTouch",
        "ui.sortable",
        "ui.bootstrap",
        "ui.grid.exporter",
        "ui.grid.infiniteScroll",
        "LocalStorageModule",
        "ngStorage",
        "ui.grid.resizeColumns",
        "long2know", // this is the multiselect module
        "ngStorage",
        "angular-confirm",
        "pendo"
    ];

    export const uicModule = angular.module(moduleName, modules);

    $(() => {
        angular.bootstrap(document.getElementById("uic"), [moduleName]);
    });
}

// (() => {
//     angular.element(document).ready(() => {
//         angular.bootstrap(document.getElementById("uic"), ["uic"]);
//     });
// })();
