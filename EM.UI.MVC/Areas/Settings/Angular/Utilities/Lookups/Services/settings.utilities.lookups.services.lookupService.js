"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var lookups;
        (function (lookups) {
            var services;
            (function (services) {
                (function () {
                    angular.module("settings.utilities.lookups.services")
                        .service("settings.utilities.lookups.services.lookupService", [
                        "settings.utilities.lookups.services.lookupGateway",
                        function (gateway) { return new LookupService(gateway); }
                    ]);
                    var LookupService = /** @class */ (function () {
                        function LookupService(gateway) {
                            this.gateway = gateway;
                        }
                        // Duplication logic so that it can be injected into other modules safely.
                        LookupService.prototype.getlookupListByCategoryId = function (lookupCategory) {
                            return this.gateway.getlookupListByCategoryId(lookupCategory);
                        };
                        return LookupService;
                    }());
                })();
            })(services = lookups.services || (lookups.services = {}));
        })(lookups = utilities.lookups || (utilities.lookups = {}));
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.utilities.lookups.services.lookupService.js.map