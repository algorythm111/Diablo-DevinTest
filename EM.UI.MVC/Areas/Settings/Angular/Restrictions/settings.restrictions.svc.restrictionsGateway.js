"use strict";
var settings;
(function (settings) {
    var restrictions;
    (function (restrictions) {
        var RestrictionGateway = /** @class */ (function () {
            function RestrictionGateway($resource, gatewaySvc, $q) {
                this.$resource = $resource;
                this.gatewaySvc = gatewaySvc;
                this.$q = $q;
            }
            RestrictionGateway.$inject = [
                "$resource",
                "gatewaySvc",
                "$q"
            ];
            return RestrictionGateway;
        }());
        restrictions.RestrictionGateway = RestrictionGateway;
        (function () {
            angular.module("settings.restrictions")
                .service("restrictionGatewaySvc", RestrictionGateway);
        })();
    })(restrictions = settings.restrictions || (settings.restrictions = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.restrictions.svc.restrictionsGateway.js.map