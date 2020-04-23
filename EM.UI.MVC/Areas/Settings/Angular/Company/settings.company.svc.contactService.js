(function () {
    "use strict";

    angular.module("settings.company").service("contactService", contactSvcFunction);

    contactSvcFunction.$inject = ["contactGatewaySvc"];
    function contactSvcFunction(gatewaySvc) {
        var me = this;
        me.gatewaySvc = gatewaySvc;

        me.getContacts = function (pageSize, pageNum, filters, sort) {
            return me.gatewaySvc.getContacts(pageSize, pageNum, filters, sort);
        };

        me.getJobTitles = function () {
            return me.gatewaySvc.getJobTitles();
        };

        me.getDistributionGroups = function () {
            return me.gatewaySvc.getDistributionGroups();
        };

        me.getParticipants = function (filter) {
            return me.gatewaySvc.getParticipants(filter);
        };

        me.getParticipantTitle = function (partId) {
            return me.gatewaySvc.getParticipantTitle(partId);
        };

        me.getCompany = function (companyId) {
            return me.gatewaySvc.getCompany(companyId);
        };
    }
})();