(function () {

    angular
        .module('admin.esppNotifications')
   .config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {
        
        // default route
        $urlRouterProvider.when('', 'Profile');

        $stateProvider.state('Profile', {
            url: '/Profile',
            templateUrl: '/EM/Areas/Administration/Angular/ESPPNotifications/admin.esppNotifications.tmpl.profile.html',
            controller: 'profileController as ctrl',
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPNOTIFICATIONS.PROFILE');
            }
        });

        $stateProvider.state('Administration', {
            url: '/Administration',
            templateUrl: '/EM/Areas/Administration/Angular/ESPPNotifications/admin.esppNotifications.tmpl.administration.html',
            controller: 'administrationController as ctrl',
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPNOTIFICATIONS.ADMINISTRATION');
            }
        });

        $stateProvider.state('History', {
            url: '/History',
            templateUrl: '/EM/Areas/Administration/Angular/ESPPNotifications/admin.esppNotifications.tmpl.history.html',
            controller: 'historyController as ctrl',
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPNOTIFICATIONS.HISTORY');
            }
        });
    }

})();