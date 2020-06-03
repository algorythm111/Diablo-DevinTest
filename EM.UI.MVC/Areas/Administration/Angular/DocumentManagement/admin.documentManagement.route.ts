(function () {
    angular.module('admin.documentManagement').config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

        // default route
        $urlRouterProvider.when('', 'DocumentLibrary');
        let detailActions: settings.company.contacts.ICallbackAction[] = [];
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
                    getActions: [() => (): settings.company.contacts.ICallbackAction[] => detailActions]
                }
            })
            .state("DocumentPackageDetail.Template", {
                url: "/TemplateDetail",
                views: {
                    "packageDetailView@DocumentPackageDetail": {
                        templateUrl: '/EM/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.tmpl.documentPackageDetailTemplate.html',
                        controller: 'adminDocumentPackageDetailTemplateController as ctrl',
                        resolve: {
                            setActions: [() => (actions: settings.company.contacts.ICallbackAction[]) => {
                                while (detailActions.pop()) {

                                }

                                actions.forEach(a => detailActions.push(a));
                            }]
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
                    }
                },
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL")
                }
            })
            ;
    }
})();