(function () {
    "use strict";

    angular.module("settings.company").service("contactGatewaySvc", gatewaySvcFunction);

    gatewaySvcFunction.$inject = ["$resource", "gatewaySvc", "$q"];
    function gatewaySvcFunction($resource, gatewaySvc, $q) {
        var me = this;

        me.getContacts = function (pageSize, pageNum, filters, sort) {
            return gatewaySvc
                .createResourceWithParams("/em/api/company/contacts", {
                    pageSize: pageSize,
                    page: pageNum,
                    filters: filters,
                    sort: sort
                })
                .query()
                .$promise;
        };

        me.getDistributionGroups = function () {
            return gatewaySvc
                .createResourceWithParams("/em/api/company/distributionGroups")
                .query()
                .$promise;
        };

        me.getParticipants = function (filter) {
            let filters = {
                participantId: filter,
                participantName: filter
            };
            return gatewaySvc
                .createResourceWithParams("/em/api/company/participants", { filters: filters })
                .query()
                .$promise;
        }
    }
})();