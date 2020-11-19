"use strict";
var settings;
(function (settings) {
    var securities;
    (function (securities) {
        /** SeedCapital Gateway service */
        var SeedCapitalGateway = /** @class */ (function () {
            function SeedCapitalGateway(gatewaySvc, $resource, $q) {
                this.gatewaySvc = gatewaySvc;
                this.$resource = $resource;
                this.$q = $q;
                this.apiUrlBase = "/em/api/seedcapital/";
            }
            SeedCapitalGateway.prototype.createConvertibleSecurity = function (security) {
                var resource = this.gatewaySvc.createResource(this.apiUrlBase + "detail");
                return resource.set(security).$promise;
            };
            SeedCapitalGateway.prototype.getSeedCapitalDetails = function (id) {
                var resource = this.gatewaySvc.createResourceWithParams(this.apiUrlBase + "detail/:id", { id: id });
                return resource.query().$promise;
            };
            SeedCapitalGateway.prototype.getProposedSeedCapitalDetails = function (id) {
                var resource = this.gatewaySvc.createResourceWithParams(this.apiUrlBase + "detail/proposed/:id", { id: id });
                return resource.query().$promise;
            };
            SeedCapitalGateway.prototype.getSeedCapitalList = function () {
                var deferred = this.$q.defer();
                this.gatewaySvc.createResource(this.apiUrlBase).query().$promise
                    .then(function (result) {
                    deferred.resolve(result.data);
                });
                return deferred.promise;
            };
            SeedCapitalGateway.prototype.getProposedSeedCapitalList = function () {
                var deferred = this.$q.defer();
                var path = this.apiUrlBase + "proposed";
                this.gatewaySvc.createResource(path).query().$promise
                    .then(function (result) {
                    deferred.resolve(result.data);
                });
                return deferred.promise;
            };
            SeedCapitalGateway.$inject = [
                "gatewaySvc",
                "$resource",
                "$q",
            ];
            return SeedCapitalGateway;
        }());
        securities.SeedCapitalGateway = SeedCapitalGateway;
        (function () {
            angular.module("settings.securities")
                .service("seedCapitalGateway", SeedCapitalGateway);
        })();
    })(securities = settings.securities || (settings.securities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.securities.svc.seedCapitalGateway.js.map