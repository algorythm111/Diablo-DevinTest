(function () {
    var modules = [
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
        "pendo"];

    angular.module("uic", modules);

    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("uic"), ["uic"]);
    });
})();
