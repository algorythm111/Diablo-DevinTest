(function () {
    'use strict';

    angular.module("admin.status").controller("statusHeaderController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "$localStorage", "statusGateway", "$q", "$state"];
    function headerControlFunction($scope, $localStorage, statusGateway,  $q, $state) {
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

        me.clientBaseUrl = "/Administration/Status/Index";
        me.needsRedirection = window.location.href.indexOf('#/') === -1 || window.location.href.indexOf('#') + 2 >= window.location.href.split('?')[0].length;
        me.routeMapping = [
            { url: 'ExerciseApprovals', route: 'ADMINISTRATION.STATUS.EXERCISEAPPROVALS'},
            { url: 'UploadStatus', route: 'ADMINISTRATION.STATUS.UPLOADSTATUS'},
            { url: 'Section16EventLog', route: 'ADMINISTRATION.STATUS.SECTION16EVENTLOG'},
            { url: 'BrokerInterface', route: 'ADMINISTRATION.STATUS.BROKERINTERFACE', enabled:() => me.connectorTypes.indexOf('Broker') > -1 },
            { url: 'ESPPIntegrations', route: 'ADMINISTRATION.STATUS.ESPPINTEGRATIONS', enabled:() => me.connectorTypes.indexOf('Broker') > -1 && me.connectorInterfaceType?.indexOf('Boomi') > -1 },
            { url: 'EsppNGIntegrations', route: 'ADMINISTRATION.STATUS.ESPPNGINTEGRATIONS', enabled:() => me.enableEsppNGIntegrationsPage && me.connectorTypes.indexOf('Broker') > -1 },
            { url: 'Integrations', route: 'ADMINISTRATION.STATUS.INTEGRATIONS', enabled:() => me.connectorTypes.indexOf('Issuer') > -1 },
            { url: 'HRPCIntegrations', route: 'ADMINISTRATION.STATUS.HRPCINTEGRATIONS', enabled:() => me.legacyHRPC == true },
            { url: 'Orders', route: 'ADMINISTRATION.STATUS.ORDERS'},
            { url: 'PreclearanceRequests', route: 'ADMINISTRATION.STATUS.PRECLEARANCEREQUESTS'},
            { url: 'BatchStatus', route: 'ADMINISTRATION.STATUS.BATCHSTATUS'},
            { url: 'ImportStatus', route: 'ADMINISTRATION.STATUS.IMPORTSTATUS'}
        ];
        
        me.redirectToTab = function() {
            if(window.location.href.indexOf(me.clientBaseUrl) > -1 && me.needsRedirection)
            {
                for (let x of me.routeMapping) {
                    if ((x.enabled === undefined || x.enabled()) && $localStorage?.userProfileLocal?.accessibleMenus?.indexOf(x.route) > -1) {
                        $state.go(x.url);
                        break;  // Navigate to First Route
                    }
                }
            }
        }

        if (connectorCheck === true && esppCheck === true) {
            promises.brokerPromise = statusGateway.getBrokerProfile();
            $q.all(promises).then(function (results) {
                me.connectorInterfaceType = results.brokerPromise.connectorInterfaceType;
                me.enableEsppNGIntegrationsPage = results.brokerPromise.enableEsppNGIntegrationsPage;
                me.redirectToTab();
            });
        }
        else {
            me.redirectToTab();
        }
    }
})();