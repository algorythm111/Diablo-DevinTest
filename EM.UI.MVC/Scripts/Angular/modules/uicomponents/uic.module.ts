module uic {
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

    export const uicModule = angular.module("uic", modules);

    const nonce = (document.querySelector('meta[name="CSP_NONCE"]') as HTMLMetaElement)?.content;
    if (nonce) {
        // add current nonce to mdTheme
        uicModule.config(["$mdThemingProvider", $mdThemingProvider => $mdThemingProvider.setNonce(nonce)]);
    }

    $(() => {
        angular.bootstrap(document.getElementById("uic"), ["uic"]);
    });
}
