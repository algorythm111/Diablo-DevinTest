(function() {
    angular.module('admin.participants').config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {

        //set defualt state

        // default route
        $urlRouterProvider.when("", "Profile");

        $stateProvider.state('Profile', {
            url: '/Profile',
            templateUrl: '/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.profile.html',
            controller: 'adminParticipantProfileController as ctrl',
            onEnter: function () {
                currentContext.set('ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.PROFILE');
            }
        });

        $stateProvider.state('Employment', {
            url: '/Employment',
            templateUrl: '/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.employment.html',
            controller: 'adminParticipantEmploymentController as ctrl',
            onEnter: function () {
                currentContext.set('ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.EMPLOYMENT');
            }
        });

        $stateProvider.state('Contact', {
            url: '/Contact',
            templateUrl: '/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.contact.html',
            controller: 'adminParticipantContactController as ctrl',
            onEnter: function () {
                currentContext.set('ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.CONTACT');
            }
        });

        $stateProvider.state('Tax', {
            url: '/Tax',
            templateUrl: '/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.tax.html',
            controller: 'adminParticipantTaxController as ctrl',
            onEnter: function () {
                currentContext.set('ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.TAXWITHHOLDING');
            }
        });

        $stateProvider.state('Compensation', {
            url: '/Compensation',
            templateUrl: '/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.compensation.html',
            controller: 'adminParticipantCompensationController as ctrl',
            onEnter: function () {
                currentContext.set('ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.COMPENSATION');
            }
        });
    }

})();