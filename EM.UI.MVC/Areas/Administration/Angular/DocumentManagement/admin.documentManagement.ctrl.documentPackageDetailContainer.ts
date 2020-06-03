namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailContainerController", [
            "$window",
            "$timeout",
            "getActions",
            "$rootScope",
            ($window, $timeout, getActions, $rootScope) => new DocumentPackageDetailController($window, $timeout, getActions, $rootScope)
        ]);

        class DocumentPackageDetailController implements ng.IController {
            vm: {
                title: string;
                newPackage: boolean;
                actions: settings.company.contacts.ICallbackAction[]
            }

            constructor($window: ng.IWindowService,
                $timeout: ng.ITimeoutService,
                getActions: () => settings.company.contacts.ICallbackAction[],
                $rootScope: ng.IRootScopeService) {
                let sections = $window.location.href.split('/');
                this.vm = {
                    title: "",
                    newPackage: this.newPackage(sections),
                    actions: []
                };

                let routed = $window.location.href.indexOf('#') <= 0;

                $timeout(1).then(() => {
                    this.vm.actions = getActions();
                    if (this.vm.newPackage) {
                        this.vm.title = "New Document Package";
                    }
                    else {
                        this.vm.title = "TODO: GET PACKAGE";
                    }
                });
                $rootScope.$on("$stateChangeSuccess", () => {
                    this.vm.actions = getActions();
                });
            }

            private newPackage(sections: string[]): boolean {
                let index = sections.lastIndexOf("DocumentPackageDetails");
                if (sections.length == index) {
                    return true; // No id value after details portion indicates new package
                }

                let packageId: number = parseInt(sections[index + 1]);
                if (isNaN(packageId) || packageId <= 0) {
                    return true;
                }

                // Id > 0 so looking for details
                return false;
            }
        }
    })();
}

