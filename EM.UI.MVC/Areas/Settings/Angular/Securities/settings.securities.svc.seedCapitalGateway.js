"use strict";
(function() {
    seedCapitalGateway.$inject = ["gatewaySvc", "$resource", "$q"];
    angular.module("settings.securities").service("seedCapitalGateway", seedCapitalGateway);

    /**
     * May not need this but wanted to separate logic duing development of convertible debt/SAFE
     * feature without affecting the 'settings.securities.svc.securityGateway'
     * @constructor
     */
    function seedCapitalGateway(gatewaySvc, $resource, $q) {
        this.$q = $q;
        this.$resource = $resource;
        this.gateway = gatewaySvc;
        this.apiUrlBase = "/em/api/seedcapital/";
    }

    seedCapitalGateway.prototype.createConvertibleSecurity = function(security) {
        var resource = this.gateway.createResource(this.apiUrlBase + "detail");
        return resource.set(security).$promise;
    };

    seedCapitalGateway.prototype.getSeedCapitalDetails = function(id) {
        var resource = this.gateway.createResourceWithParams(this.apiUrlBase + "detail/:id", { id: id });
        return resource.query().$promise;
    };

    seedCapitalGateway.prototype.getSeedCapitalList = function() {
        var deferred = this.$q.defer();
        this.gateway.createResource(this.apiUrlBase).query().$promise
            .then(function(result) {
                deferred.resolve(result.data);
            });
        return deferred.promise;
    };
})();
