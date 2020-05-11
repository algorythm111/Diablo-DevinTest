namespace settings.company {
    (function () {
        angular.module("settings.company").controller("settings.company.contactListController", [
            "settings.company.contacts.contactListControllerService",
            "$scope",
            "uiAlertsService",
            "$q",
            (contactListControllerService, $scope, uiAlertsService, $q) => new CompanyContactListController(contactListControllerService, $scope, uiAlertsService, $q)]);

        class CompanyContactListController implements ng.IController {
            constructor(private contactListControllerService: settings.company.contacts.ICompanyContactListControllerService,
                private $scope: settings.company.contacts.ICompanyContactControllerScope,
                private uiAlertsService: any,
                private $q: ng.IQService) {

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

            private dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: setttingscompanydtos.ISort) {
                return this.contactListControllerService.dataPager(pageSize, pageNum, asOfDat, filters, sort, this.$scope);
            }

            private onClick(contact: setttingscompanydtos.ICompanyContactDto) {
                return this.contactListControllerService.onClick(contact);
            } 

            private createContact() {
                return this.contactListControllerService.createContact();
            }
        }
    }) ()
}