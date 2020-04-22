(function () {
    'use strict';

    angular.module('admin.documentManagement').service('docMgmtGatewaySvc', gatewaySvcFunction);

    gatewaySvcFunction.$inject = ["$resource", "gatewaySvc", "$q"];
    function gatewaySvcFunction($resource, gatewaySvc, $q) {
        var me = this;

        me.gatewaySvc = gatewaySvc;
    }

}) ();