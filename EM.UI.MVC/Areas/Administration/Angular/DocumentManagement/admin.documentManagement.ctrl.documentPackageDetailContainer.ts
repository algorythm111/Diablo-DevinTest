namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailContainerController", [
            "$timeout",
            "getActions",
            "$rootScope",
            "package",
            ($timeout, getActions, $rootScope, existingPackage) => new DocumentPackageDetailController($timeout, getActions, $rootScope, existingPackage)
        ]);

        class DocumentPackageDetailController implements ng.IController {
            vm: {
                title: string;
                newPackage: boolean;
                actions: settings.company.contacts.ICallbackAction[]
            }

            constructor($timeout: ng.ITimeoutService,
                getActions: () => settings.company.contacts.ICallbackAction[],
                $rootScope: ng.IRootScopeService,
                existingPackage: documentPackages.IPackageDto) {
                this.vm = {
                    title: "",
                    newPackage: existingPackage === null,
                    actions: []
                };

                $timeout(1).then(() => {
                    this.vm.actions = getActions();
                    if (this.vm.newPackage) {
                        this.vm.title = "New Document Package";
                    }
                    else {
                        this.vm.title = existingPackage.name;
                    }
                });
                $rootScope.$on("$stateChangeSuccess", () => {
                    this.vm.actions = getActions();
                });
            }
        }
    })();
}

