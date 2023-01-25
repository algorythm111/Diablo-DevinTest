"use strict";
var settings;
(function (settings) {
    var dashboardEditor;
    (function (dashboardEditor) {
        dashboardEditor.dashboardEditorModule = angular.module("settings.dashboardEditor", [
            "tokenmgmt", "gateway", "ngResource", 'ngAnimate', 'treasure-overlay-spinner',
            'ui.router', "ui.bootstrap", 'ngStorage', 'account', 'ngAria',
            'util', "checklist-model", "jcs-autoValidate", "uic", "angular-confirm"
        ]);
        $(function () {
            angular.bootstrap(document.getElementById("settings.dashboardEditor"), ["settings.dashboardEditor"]);
        });
    })(dashboardEditor = settings.dashboardEditor || (settings.dashboardEditor = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.dashboardeditor.module.js.map