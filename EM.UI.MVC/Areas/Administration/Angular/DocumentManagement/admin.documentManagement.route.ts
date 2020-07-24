(function () {
    angular.module('admin.documentManagement').config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

        // default route
        $urlRouterProvider.when('', 'DocumentLibrary');
        let detailActions: uic.types.ICallbackAction[] = [];
        $stateProvider
            .state('DocumentLibrary',
                {
                    url: '/DocumentLibrary',
                    templateUrl: '/EM/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.tmpl.documentLibrary.html',
                    controller: 'adminDocumentLibraryController as ctrl',
                    onEnter: function () {
                        currentContext.set('ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTLIBRARY');
                    }
                })
            .state('DocumentPackages', {
                url: '/DocumentPackages',
                templateUrl: '/EM/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.tmpl.documentPackages.html',
                controller: 'adminDocumentPackagesController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES');
                }
            })
            .state("DocumentPackageDetail", {
                url: "/DocumentPackageDetail",
                templateUrl: '/EM/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.tmpl.documentPackageDetail.html',
                controller: "adminDocumentPackageDetailContainerController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL")
                },
                resolve: {
                    getActions: [() => (): uic.types.ICallbackAction[] => detailActions],
                    package: ["$window", "admin.documentManagement.documentPackages.documentPackageService", ($window, documentPackageService) => getPackage($window, documentPackageService)]
                }
            })
            .state("DocumentPackageDetail.Template", {
                url: "/TemplateDetail",
                views: {
                    "packageDetailView@DocumentPackageDetail": {
                        templateUrl: '/EM/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.tmpl.documentPackageDetailTemplate.html',
                        controller: 'adminDocumentPackageDetailTemplateController as ctrl',
                        resolve: {
                            setActions: [() => (actions: uic.types.ICallbackAction[]) => {
                                while (detailActions.pop()) { }
                                actions.forEach(a => detailActions.push(a));
                            }],
                            package: ["$window", "admin.documentManagement.documentPackages.documentPackageService", ($window, documentPackageService) => getPackage($window, documentPackageService)]
                        }
                    }
                },
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL")
                }
            })
            .state("DocumentPackageDetail.Summary", {
                url: "/SummaryDetail",
                views: {
                    "packageDetailView@DocumentPackageDetail": {
                        templateUrl: '/EM/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.tmpl.documentPackageDetailSummary.html',
                        controller: 'adminDocumentPackageDetailSummaryController as ctrl',
                        resolve: {
                            setActions: [() => (actions: uic.types.ICallbackAction[]) => {
                                while (detailActions.pop()) { }
                                actions.forEach(a => detailActions.push(a));
                            }],
                            package: ["$window", "admin.documentManagement.documentPackages.documentPackageService", ($window, documentPackageService) => getPackage($window, documentPackageService)]
                        }
                    }
                },
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL")
                }
            })
            .state("EnvelopeDetail", {
                url: "/EnvelopeDetail?packageId&entityId&linkType",
                onEnter: () => currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.ENVELOPE.DETAIL"),
                controller: "admin.documentManagement.documentEnvelopes.envelopeDetailController",
                controllerAs: "ctrl",
                templateUrl: "/EM/Areas/Administration/Angular/DocumentManagement/DocumentEnvelopes/admin.documentManagement.documentEnvelopes.tmpl.envelopeDetail.html"
            })
            ;

        function getPackage($window: ng.IWindowService, documentPackageService: admin.documentManagement.documentPackages.IDocumentPackageService):
            ng.IPromise<admin.documentManagement.documentPackages.IPackageDto> {
            let sections = $window.location.href.split('/');
            let index = sections.lastIndexOf("DocumentPackageDetails");
            if (sections.length == index) {
                return null; // No id value after details portion indicates new package
            }

            let packageId: number = parseInt(sections[index + 1]);
            if (isNaN(packageId) || packageId <= 0) {
                return null;
            }

            // Id > 0 so looking for details
            return documentPackageService.getPackageSummary(packageId)
                .then(r => r.data);
        }
    }
})();