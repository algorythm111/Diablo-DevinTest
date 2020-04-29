(function () {
    "use strict";

    angular.module("settings.company").service("contactService", contactSvcFunction);

    contactSvcFunction.$inject = ["contactGatewaySvc", "$q"];
    function contactSvcFunction(gatewaySvc, $q) {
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
            let eqHolderCodeFilter = {
                equityHolderCode: [filter]
            };
            let displayNameFilter = {
                displayName: [filter]
            };

            let eqhPromise = me.gatewaySvc.getParticipants(eqHolderCodeFilter, 50);
            let namePromise = me.gatewaySvc.getParticipants(displayNameFilter, 50);

            return $q.all([eqhPromise, namePromise])
                .then(function (results) {
                    let data = {};
                    results.forEach(function (result) {
                        result.data.forEach(function (d) {
                            data[d.id] = d;
                        });
                    });

                    return Object.values(data);
                });
        };

        me.getParticipantTitle = function (partId) {
            return me.gatewaySvc.getParticipantTitle(partId);
        };

        me.getCompany = function (companyId) {
            return me.gatewaySvc.getCompany(companyId);
        };

        me.createContact = function (contact) {
            return me.gatewaySvc.createContact(contact);
        };

        me.getEquityHolder = function (equityHolderId) {
            return me.gatewaySvc.getEquityHolder(equityHolderId);
        };
    }
})();