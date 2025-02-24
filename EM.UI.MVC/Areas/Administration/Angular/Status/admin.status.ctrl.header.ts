(function () {
    'use strict';

    angular.module("admin.status").controller("statusHeaderController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "$localStorage", "statusGateway", "$q"];
    function headerControlFunction($scope, $localStorage, statusGateway,  $q) {
        var me = this;
        var promises = {
            brokerPromise: statusGateway.getBrokerProfile()
        };

        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        me.localStorage = $localStorage["userProfileLocal"];
        me.accessibleMenus = me.localStorage["accessibleMenus"];
        me.connectorTypes = me.localStorage["connectorTypes"];
        me.legacyHRPC = me.localStorage["legacyHRPC"];
        me.roleName = me.localStorage["roleName"];

        var connectorCheck = false;
        var esppCheck = false;
        if (me.connectorTypes) {
            for (var i = 0; i < me.connectorTypes.length; i++) {
                if (me.connectorTypes[i].indexOf('Broker') >= 0) {
                    connectorCheck = true;
                }
            }
        }
        if (me.accessibleMenus) {
            for (var j = 0; j < me.accessibleMenus.length; j++) {
                if (me.accessibleMenus[j].indexOf('ADMINISTRATION.STATUS.ESPPINTEGRATIONS') >= 0 || 
                    me.accessibleMenus[j].indexOf('ADMINISTRATION.STATUS.ESPPNGINTEGRATIONS') >= 0) {
                    esppCheck = true;
                }
            }
        }

        if (connectorCheck === true && esppCheck === true) {
            promises.brokerPromise = statusGateway.getBrokerProfile();
            $q.all(promises).then(function (results) {
                me.connectorInterfaceType = results.brokerPromise.connectorInterfaceType;
                me.enableESPPNGIntegrationsPage = results.brokerPromise.enableESPPNGIntegrationsPage;
            });
        }
    }

})();