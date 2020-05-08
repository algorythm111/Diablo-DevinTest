"use strict";
var settings;
(function (settings) {
    var company;
    (function (company) {
        var contacts;
        (function (contacts) {
            (function () {
                angular.module("settings.company.contacts").service("settings.company.contacts.contactService", [
                    "$q",
                    "settings.company.contacts.companyContactGatewaySvc",
                    function ($q, companyContactGatewaySvc) { return new CompanyContactService($q, companyContactGatewaySvc); }
                ]);
                var CompanyContactService = /** @class */ (function () {
                    function CompanyContactService($q, companyContactGatewaySvc) {
                        this.$q = $q;
                        this.companyContactGatewaySvc = companyContactGatewaySvc;
                    }
                    CompanyContactService.prototype.getContacts = function (pageSize, pageNum, filters, sort) {
                        return this.companyContactGatewaySvc.getContacts(pageSize, pageNum, filters, sort);
                    };
                    CompanyContactService.prototype.getJobTitles = function () {
                        return this.companyContactGatewaySvc.getJobTitles();
                    };
                    CompanyContactService.prototype.getDistributionGroups = function () {
                        return this.companyContactGatewaySvc.getDistributionGroups();
                    };
                    CompanyContactService.prototype.getEquityHolders = function (filter) {
                        var eqHolderCodeFilter = new Map();
                        eqHolderCodeFilter.set("equityHolderCode}", [filter]);
                        var displayNameFilter = new Map();
                        displayNameFilter.set("displayName}", [filter]);
                        var eqhPromise = this.companyContactGatewaySvc.getEquityHolders(eqHolderCodeFilter, 50);
                        var namePromise = this.companyContactGatewaySvc.getEquityHolders(displayNameFilter, 50);
                        return this.$q.all([eqhPromise, namePromise])
                            .then(function (results) {
                            // Map the two queries together into a single collection
                            var map = new Map();
                            results[0].data.forEach(function (d) { return map.set(d.id, d); });
                            results[1].data.forEach(function (d) { return map.set(d.id, d); });
                            var ret = Array.from(map.values());
                            ret.forEach(function (eqh) { return eqh.displayNameAndEquityHolderCode = eqh.displayName + " (" + eqh.equityHolderCode + ")"; });
                            return ret;
                        });
                    };
                    CompanyContactService.prototype.getEquityHolder = function (id) {
                        return this.companyContactGatewaySvc.getEquityHolder(id);
                    };
                    CompanyContactService.prototype.getCompany = function (id) {
                        return this.companyContactGatewaySvc.getCompany(id);
                    };
                    CompanyContactService.prototype.createContact = function (contact) {
                        return this.companyContactGatewaySvc.createContact(contact);
                    };
                    return CompanyContactService;
                }());
            })();
        })(contacts = company.contacts || (company.contacts = {}));
    })(company = settings.company || (settings.company = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.company.contacts.svc.companyContactService.js.map