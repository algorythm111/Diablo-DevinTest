"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var MainUtilitiesService = /** @class */ (function () {
            function MainUtilitiesService() {
                this.isInitialized = { intialized: false };
            }
            return MainUtilitiesService;
        }());
        utilities.MainUtilitiesService = MainUtilitiesService;
        angular.module('settings.util').service('utilitiesMainSvc', MainUtilitiesService);
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.util.svc.utilMainService.js.map