"use strict";
var settings;
(function (settings) {
    var company;
    (function (company) {
        var contacts;
        (function (contacts) {
            (function () {
                angular.module("settings.company.contacts").service("settings.company.contacts.contactListControllerService", [
                    "settings.company.contacts.contactService",
                    "uiAlertsService",
                    "$q",
                    function (contactService, uiAlertsService, $q) { return new CompanyContactListControllerService(contactService, uiAlertsService, $q); }
                ]);
                var CompanyContactListControllerService = /** @class */ (function () {
                    function CompanyContactListControllerService(contactService, uiAlertsService, $q) {
                        this.contactService = contactService;
                        this.uiAlertsService = uiAlertsService;
                        this.$q = $q;
                    }
                    CompanyContactListControllerService.prototype.configure = function ($scope) {
                        $scope.isLoaded = true;
                        $scope.spinnerStatus = {
                            active: false
                        };
                        $scope.selectedContacts = [];
                        $scope.columnDefs = [
                            { field: "displayName", displayName: "NAME", visible: true },
                            { field: "equityHolderCode", displayName: "PARTICIPANT ID", visible: true },
                            { field: "jobTitle.value", displayName: "TITLE", visible: true, filter: { type: "select" } },
                            { field: "distributionGroupsDisplay", displayName: "DISTRIBUTION GROUP", visible: true, filter: { type: "select" } },
                            { field: "companyName", displayName: "COMPANY NAME", visible: false },
                            { field: "email", displayName: "EMAIL", visible: true },
                            { field: "phone", displayName: "MOBILE PHONE", visible: true },
                            { field: "lastModifiedDateVm", displayName: "LAST MODIFIED DATE", visible: true, type: 'date', cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
                        ];
                        $scope.message = null;
                        $scope.jobTitlePromise = this.contactService.getJobTitles();
                        $scope.jobTitlePromise.then(function (results) { return $scope.jobTitles = results.data.lookupValues; });
                        $scope.distributionGroupsPromise = this.contactService.getDistributionGroups();
                        $scope.distributionGroupsPromise.then(function (results) { return $scope.distributionGroups = results.data.lookupValues; });
                        $scope.serverFilters = this.$q.all([$scope.distributionGroupsPromise, $scope.jobTitlePromise])
                            .then(function (promises) {
                            return [
                                {
                                    id: "distributionGroupsDisplay",
                                    value: promises[0].data.lookupValues.map(function (lv) { return lv.value; })
                                },
                                {
                                    id: "jobTitle.value",
                                    value: promises[1].data.lookupValues.map(function (lv) { return lv.value; })
                                }
                            ];
                        });
                        this.uiAlertsService.clearAlerts();
                    };
                    CompanyContactListControllerService.prototype.dataPager = function (pageSize, pageNum, asOfDat, filters, sort, $scope) {
                        var _this = this;
                        this.uiAlertsService.clearAlerts();
                        var filterModel = {};
                        var sortModel = {};
                        if (filters !== undefined && filters !== null) {
                            Object.keys(filters).forEach(function (k) {
                                if (k === "distributionGroupsDisplay") {
                                    filterModel["distributionGroups"] = filters[k];
                                }
                                else if (k == "jobTitle.value") {
                                    filterModel["jobTitle"] = filters[k];
                                }
                                else if (k == "lastModifiedDateVm") {
                                    filterModel["lastModifiedDate"] = filters[k];
                                }
                                else {
                                    filterModel[k] = filters[k];
                                }
                            });
                        }
                        if (sort !== undefined && sort !== null) {
                            if (sort.sortColumn === "distributionGroupsDisplay") {
                                sort.sortColumn = "distributionGroups";
                            }
                            else if (sort.sortColumn == "jobTitle.value") {
                                sort.sortColumn = "jobTitle";
                            }
                            else if (sort.sortColumn == "lastModifiedDateVm") {
                                sort.sortColumn = "lastModifiedDate";
                            }
                        }
                        var promise = this.$q.all([$scope.jobTitlePromise, $scope.distributionGroupsPromise])
                            .then(function () {
                            return _this.contactService.getContacts(pageSize, pageNum, filterModel, sort)
                                .then(function (res) {
                                res.data = res.data.map(function (d) { return _this.mapContactToVM(d, $scope.distributionGroups, $scope.jobTitles); });
                                return res;
                            });
                        });
                        promise.catch(function () {
                            _this.uiAlertsService.clearAlerts();
                            _this.uiAlertsService.addNewAlert({
                                type: "danger",
                                message: "Unable to retrieve contacts."
                            });
                        });
                        return promise;
                    };
                    CompanyContactListControllerService.prototype.onClick = function (contact) {
                        alert(contact); // Row in table was clicked
                    };
                    CompanyContactListControllerService.prototype.createContact = function () {
                        window.location.href = '/em/Settings/Company/CompanyContactDetails';
                    };
                    CompanyContactListControllerService.prototype.mapContactToVM = function (contact, distributionGroups, jobTitles) {
                        var vm = {
                            active: contact.active,
                            companyName: contact.companyName,
                            displayName: contact.displayName,
                            distributionGroupIds: contact.distributionGroupIds,
                            email: contact.email,
                            equityHolderId: contact.equityHolderId,
                            equityHolderCode: contact.equityHolderCode,
                            firstName: contact.firstName,
                            id: contact.id,
                            jobTitleId: contact.jobTitleId,
                            lastModifiedDate: contact.lastModifiedDate,
                            lastModifiedDateVm: new Date(contact.lastModifiedDate),
                            lastName: contact.lastName,
                            phone: contact.phone,
                            distributionGroups: contact.distributionGroupIds.map(function (dgi) { return distributionGroups.find(function (dg) { return dg.id === dgi; }); }),
                            jobTitle: jobTitles.find(function (jt) { return jt.id == contact.jobTitleId; }),
                            distributionGroupsDisplay: null
                        };
                        vm.distributionGroupsDisplay = vm.distributionGroups.map(function (dg) { return dg.value; }).join(", ");
                        return vm;
                    };
                    return CompanyContactListControllerService;
                }());
            })();
        })(contacts = company.contacts || (company.contacts = {}));
    })(company = settings.company || (settings.company = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.company.contacts.ctrl.contactList.js.map