"use strict";
var Settings;
(function (Settings) {
    var Util;
    (function (Util) {
        var RetirementEligibility;
        (function (RetirementEligibility) {
            RetirementEligibility.retirementEligibilityModule = angular.module("settings.util.retirementeligibility", [
                "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner", "ui.router",
                "ui.bootstrap", "ngStorage", "account", "ngAria", "util", "checklist-model", "jcs-autoValidate",
                "uic", "userprofile", "angular-confirm"
            ]);
            $(function () {
                angular.bootstrap(document.getElementById("settings.util.retirementeligibility"), ["settings.util.retirementeligibility"]);
            });
        })(RetirementEligibility = Util.RetirementEligibility || (Util.RetirementEligibility = {}));
    })(Util = Settings.Util || (Settings.Util = {}));
})(Settings || (Settings = {}));
//# sourceMappingURL=settings.util.retirementeligibility.module.js.map