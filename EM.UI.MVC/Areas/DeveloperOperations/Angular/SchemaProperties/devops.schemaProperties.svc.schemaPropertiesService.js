"use strict";
(function () {
    'use strict';
    angular.module("devops.schemaProperties").service("devopsSchemaPropertiesService", svcFn);
    svcFn.$inject = ["devopsSchemaPropertiesGatewayService"];
    function svcFn(devopsSchemaPropertiesGatewayService) {
        var me = this;
        me.schemaNames = [
            { id: 'ENGSPL1', value: 'ENGSPL1' },
            { id: 'ENGSPL2', value: 'ENGSPL2' },
            { id: 'ENGSPL3', value: 'ENGSPL3' },
            { id: 'ENGSPL4', value: 'ENGSPL4' },
            { id: 'ENGSPL5', value: 'ENGSPL5' },
            { id: 'ENGSPL6', value: 'ENGSPL6' },
            { id: 'ENGSHAD', value: 'ENGSHAD' },
            { id: 'ENGWEBMANSHAD', value: 'ENGWEBMANSHAD' },
            { id: 'QAINTMANSHAD', value: 'QAINTMANSHAD' },
            { id: 'ENGDEV', value: 'ENGDEV' },
            { id: 'CORPVMENG7', value: 'CORPVMENG7' },
            { id: 'ENGBAMLDEV', value: 'ENGBAMLDEV' },
            { id: 'ENGTDACLDEV', value: 'ENGTDACLDEV' }
        ];
        me.getSchemaPropertiesPromise = function (schemaName) {
            var getPromise = devopsSchemaPropertiesGatewayService.getSchemaProperties(schemaName);
            return getPromise;
        };
    }
})();
//# sourceMappingURL=devops.schemaProperties.svc.schemaPropertiesService.js.map