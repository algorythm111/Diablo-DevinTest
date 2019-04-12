(function() {
    'use strict';

    angular.module('settings.util').service('utilitiesGatewaySvc', gatewaySvcFunction);

    gatewaySvcFunction.$inject = ["$resource", "gatewaySvc", "$q"];
    function gatewaySvcFunction($resource, gatewaySvc, $q) {
        var me = this;

    }

})();