"use strict";
var admin;
(function (admin) {
    var grants;
    (function (grants) {
        (function () {
            var GrantsRsEventConfirmController = /** @class */ (function () {
                function GrantsRsEventConfirmController(eventType, processedType, eventsProcessed, rsuDeferralsProcessed, securityIssuesProcessed, showingExtraInfo, isPiu) {
                    this.eventType = eventType;
                    this.processedType = processedType;
                    this.eventsProcessed = eventsProcessed;
                    this.rsuDeferralsProcessed = rsuDeferralsProcessed;
                    this.securityIssuesProcessed = securityIssuesProcessed;
                    this.showingExtraInfo = showingExtraInfo;
                    this.isPiu = isPiu;
                    this.okAndRedirect = function () {
                        window.location.href = '/em/Administration/Transactions/Index#/Transactions';
                    };
                }
                return GrantsRsEventConfirmController;
            }());
            angular.module("admin.grants")
                .controller('adminGrantsRSEventConfirmController', ["eventType", "processedType", "eventsProcessed", "rsuDeferralsProcessed", "securityIssuesProcessed", "showingExtraInfo", "isPiu",
                function (eventType, processedType, eventsProcessed, rsuDeferralsProcessed, securityIssuesProcessed, showingExtraInfo, isPiu) { return new GrantsRsEventConfirmController(eventType, processedType, eventsProcessed, rsuDeferralsProcessed, securityIssuesProcessed, showingExtraInfo, isPiu); }]);
        })();
    })(grants = admin.grants || (admin.grants = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.grants.ctrl.rsEventConfirm.js.map