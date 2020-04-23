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

        me.getJobTitles = function () {
            return gatewaySvc
                .createResourceWithParams("/em/api/lookup/category/7")
                .query()
                .$promise;
        };

        me.getDistributionGroups = function () {
            return gatewaySvc
                .createResourceWithParams("/em/api/lookup/category/36")
                .query()
                .$promise;
        };

        me.getParticipants = function (filter) {
            let filters = {
                displayName: [filter],
                equityHolderCode: [filter]
            };
            return gatewaySvc
                .createResourceWithParams("/em/api/company/participants", { filters: filters })
                .query()
                .$promise;
        };

        me.getParticipantTitle = function (partId) {
            var getParticipantResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id', { id: partId, asOfDate: new Date() }, false);
            return getParticipantResource.query().$promise;
        };

        me.getCompany = function (companyId) {
            return gatewaySvc.createResourceWithParams("/em/api/company/" + companyId)
                .query()
                .$promise;
        };
    }
})();