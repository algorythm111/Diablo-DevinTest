"use strict";
var settings;
(function (settings) {
    var company;
    (function (company) {
        (function () {
            angular.module("settings.company").controller("settings.company.contactListController", [
                "settings.company.contacts.contactListController",
                "$scope",
                "uiAlertsService",
                "$q",
                function (contactListController, $scope, uiAlertsService, $q) { return new CompanyContactListController(contactListController, $scope, uiAlertsService, $q); }
            ]);
            var CompanyContactListController = /** @class */ (function () {
                function CompanyContactListController(contactListController, $scope, uiAlertsService, $q) {
                    this.contactListController = contactListController;
                    this.$scope = $scope;
                    this.uiAlertsService = uiAlertsService;
                    this.$q = $q;
                }
                return CompanyContactListController;
            }());
        })();
    })(company = settings.company || (settings.company = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.company.ctrl.contactList.js.map