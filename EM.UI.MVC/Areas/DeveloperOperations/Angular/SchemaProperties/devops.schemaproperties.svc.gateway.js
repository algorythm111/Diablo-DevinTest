"use strict";
(function () {
    'use strict';
    angular.module("devops.schemaProperties").service("devopsSchemaPropertiesGatewayService", gatewayFn);
    gatewayFn.$inject = ["$resource", "gatewaySvc"];
    function gatewayFn($resource, gatewaySvc) {
        var me = this;
        me.getSchemaProperties = function (schemaName) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/schema/schemaproperties', { schemaName: schemaName });
            var promise = resource.query().$promise;
            return promise;
        };
    }
})();
//# sourceMappingURL=devops.schemaproperties.svc.gateway.js.map