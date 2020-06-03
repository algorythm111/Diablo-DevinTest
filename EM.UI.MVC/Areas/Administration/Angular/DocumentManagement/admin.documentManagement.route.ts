(function () {
    angular.module('admin.documentManagement').config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

        // default route
        $urlRouterProvider.when('', 'DocumentLibrary');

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
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL")
                }
            })
            .state("DocumentPackageDetail.Template", {
                url: "/TemplateDetail",
                views: {
                    "packageDetailView@DocumentPackageDetail": {
                        templateUrl: '/EM/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.tmpl.documentPackageTemplateDetail.html',
                        controller: 'adminDocumentPackageTemplateDetailController as ctrl',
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
                        templateUrl: '/EM/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.tmpl.documentPackageSummaryDetail.html',
                        controller: 'adminDocumentPackageSummaryDetailController as ctrl',
                    }
                },
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL")
                }
            })
            ;
    }
})();