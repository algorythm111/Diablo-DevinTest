"use strict";
var settings;
(function (settings) {
    var company;
    (function (company) {
        (function () {
            angular.module("settings.company").controller("settings.company.contactListController", [
                "settings.company.contacts.contactListControllerService",
                "$scope",
                "uiAlertsService",
                "$q",
                function (contactListControllerService, $scope, uiAlertsService, $q) { return new CompanyContactListController(contactListControllerService, $scope, uiAlertsService, $q); }
            ]);
            var CompanyContactListController = /** @class */ (function () {
                function CompanyContactListController(contactListControllerService, $scope, uiAlertsService, $q) {
                    this.contactListControllerService = contactListControllerService;
                    this.$scope = $scope;
                    this.uiAlertsService = uiAlertsService;
                    this.$q = $q;
                    $scope.dataPager = this.dataPager.bind(this);
                    $scope.onClick = this.onClick.bind(this);
                    $scope.createContact = this.createContact.bind(this);
                    $scope.actionList = [
                        {
                            action: $scope.createContact,
                            disabled: false,
                            displayName: "NEW CONTACT"
                        }
                    ];
                    this.contactListControllerService.configure($scope);
                }
                CompanyContactListController.prototype.dataPager = function (pageSize, pageNum, asOfDat, filters, sort) {
                    return this.contactListControllerService.dataPager(pageSize, pageNum, asOfDat, filters, sort, this.$scope);
                };
                CompanyContactListController.prototype.onClick = function (contact) {
                    return this.contactListControllerService.onClick(contact);
                };
                CompanyContactListController.prototype.createContact = function () {
                    return this.contactListControllerService.createContact();
                };
                return CompanyContactListController;
            }());
        })();
    })(company = settings.company || (settings.company = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.company.ctrl.contactList.js.map