"use strict";
var settings;
(function (settings) {
    var company;
    (function (company) {
        (function () {
            angular.module("settings.company").controller("settings.company.contactListController", [
                "settings.company.contacts.contactListControllerService",
                "uiAlertsService",
                "$q",
                function (contactListControllerService, uiAlertsService, $q) { return new CompanyContactListController(contactListControllerService, uiAlertsService); }
            ]);
            var CompanyContactListController = /** @class */ (function () {
                function CompanyContactListController(contactListControllerService, uiAlertsService) {
                    this.contactListControllerService = contactListControllerService;
                    this.uiAlertsService = uiAlertsService;
                    this.listVm = null;
                    this.actions = {
                        createContact: this.createContact.bind(this),
                        dataPager: this.dataPager.bind(this),
                        onClick: this.onClick.bind(this)
                    };
                    this.vm = {
                        actionList: [
                            {
                                action: this.actions.createContact,
                                disabled: false,
                                displayName: "NEW CONTACT"
                            }
                        ]
                    };
                    this.listVm = this.contactListControllerService.getViewModel();
                    this.uiAlertsService.clearAlerts();
                }
                CompanyContactListController.prototype.dataPager = function (pageSize, pageNum, asOfDat, filters, sort) {
                    return this.contactListControllerService.dataPager(pageSize, pageNum, asOfDat, filters, sort, this.listVm);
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