(function () {
    'use strict';

    angular.module('admin.comms').service('commsGatewaySvc', gatewaySvcFunction);

    gatewaySvcFunction.$inject = ["$resource", "gatewaySvc", "$q"];
    function gatewaySvcFunction($resource, gatewaySvc, $q) {
        var me = this;

    }

})();