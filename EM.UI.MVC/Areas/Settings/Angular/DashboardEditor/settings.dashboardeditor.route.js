(function () {
    'use strict';

    angular
        .module('settings.dashboardEditor')
        .config(routeConfig);
        
    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {

        // default route
        $urlRouterProvider.when('', 'Messages');

        $stateProvider.state('Messages', {
            url: '/Messages',
            templateUrl: '/EM/Areas/Settings/Angular/DashboardEditor/settings.dashboardEditor.tmpl.Messages.html',
            controller: 'settingsDashboardEditorMessagesController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.DASHBOARDEDITOR.MESSAGES');
            }
        });

        $stateProvider.state('Images', {
            url: '/Images',
            templateUrl: '/EM/Areas/Settings/Angular/DashboardEditor/settings.dashboardEditor.tmpl.Images.html',
            controller: 'settingsDashboardEditorImagesController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.DASHBOARDEDITOR.IMAGES');
            }
        });
    }
})();
