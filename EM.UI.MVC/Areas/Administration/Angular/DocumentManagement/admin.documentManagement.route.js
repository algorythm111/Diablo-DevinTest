(function () {
    angular.module('admin.documentManagement').config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {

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
        $stateProvider.state("DocumentPackages.Detail", {
            url: "/Detail/:id",
            views: {
                "packageLibMain@DocumentPackages": {
                    templateUrl: "/EM/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.tmpl.documentPackageDetail.html",
                    controller: "adminDocumentPackageDetailController as ctrl",
                    resolve: {
                        documentId: ["$stateParams", function ($stateParams) {
                            return $stateParams.id;
                        }]
                    }
                }
            },
            onEnter: function () {
                currentContext.set('ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL');
            }
        });;
    }
})();