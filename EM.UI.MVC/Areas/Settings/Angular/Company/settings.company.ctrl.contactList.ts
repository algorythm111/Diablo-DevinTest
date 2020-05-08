namespace settings.company {
    (function () {
        angular.module("settings.company").controller("settings.company.contactListController", [
            "settings.company.contacts.contactListController",
            "$scope",
            "uiAlertsService",
            "$q",
            (contactListController, $scope, uiAlertsService, $q) => new CompanyContactListController(contactListController, $scope, uiAlertsService, $q)]);

        class CompanyContactListController implements ng.IController {
            constructor(private contactListController: any,
                private $scope: any,
                private uiAlertsService: any,
                private $q: ng.IQService) {


            }
        }
    }) ()
}