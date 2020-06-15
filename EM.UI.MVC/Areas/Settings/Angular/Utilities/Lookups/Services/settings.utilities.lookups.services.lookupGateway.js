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
                        .service("settings.utilities.lookups.services.lookupGateway", [
                        "gatewaySvc",
                        function (gateway) { return new LookupGateway(gateway); }
                    ]);
                    var LookupGateway = /** @class */ (function () {
                        function LookupGateway(gateway) {
                            this.gateway = gateway;
                        }
                        // Duplication logic so that it can be injected into other modules safely.
                        LookupGateway.prototype.getlookupListByCategoryId = function (lookupCategoryId) {
                            var promise = this.gateway.createResourceWithParams("/em/api/lookup/category/:id", { id: lookupCategoryId });
                            return promise.query().$promise;
                        };
                        return LookupGateway;
                    }());
                })();
            })(services = lookups.services || (lookups.services = {}));
        })(lookups = utilities.lookups || (utilities.lookups = {}));
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.utilities.lookups.services.lookupGateway.js.map