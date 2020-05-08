"use strict";
var settings;
(function (settings) {
    var company;
    (function (company) {
        var contacts;
        (function (contacts) {
            (function () {
                angular.module("settings.company.contacts")
                    .service("settings.company.contacts.companyContactGatewaySvc", ["gatewaySvc", function (gatewaySvc) { return new CompanyContactGateway(gatewaySvc); }]);
                var CompanyContactGateway = /** @class */ (function () {
                    function CompanyContactGateway(gatewaySvc) {
                        this.gatewaySvc = gatewaySvc;
                    }
                    CompanyContactGateway.prototype.getContacts = function (pageSize, pageNum, filters, sort) {
                        return this.gatewaySvc
                            .createResourceWithParams("/em/api/companycontacts/contacts", {
                            pageSize: pageSize,
                            page: pageNum,
                            filters: filters,
                            sort: sort
                        })
                            .query()
                            .$promise;
                    };
                    CompanyContactGateway.prototype.getJobTitles = function () {
                        return this.gatewaySvc
                            .createResourceWithParams("/em/api/lookup/category/7")
                            .query()
                            .$promise;
                    };
                    CompanyContactGateway.prototype.getDistributionGroups = function () {
                        return this.gatewaySvc
                            .createResourceWithParams("/em/api/lookup/category/36")
                            .query()
                            .$promise;
                    };
                    CompanyContactGateway.prototype.getEquityHolders = function (filters, pageSize) {
                        return this.gatewaySvc
                            .createResourceWithParams("/em/api/companycontacts/participants", { filters: filters, pageSize: pageSize })
                            .query()
                            .$promise;
                    };
                    CompanyContactGateway.prototype.getEquityHolder = function (id) {
                        return this.gatewaySvc.createResourceWithParams("/em/api/equityHolder/" + id, { asOfDate: new Date() })
                            .query()
                            .$promise;
                    };
                    CompanyContactGateway.prototype.getCompany = function (id) {
                        return this.gatewaySvc.createResourceWithParams("/em/api/company/" + id)
                            .query()
                            .$promise;
                    };
                    CompanyContactGateway.prototype.createContact = function (contact) {
                        return this.gatewaySvc.createResourceWithParams("/em/api/companycontacts/contacts")
                            .set(contact)
                            .$promise;
                    };
                    return CompanyContactGateway;
                }());
            })();
        })(contacts = company.contacts || (company.contacts = {}));
    })(company = settings.company || (settings.company = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.company.contacts.svc.companyContactGateway.js.map