module admin.participants {    
    const clientBaseUrl = "/Administration/Participants/Detail/";
    
    const routeMapping = [
        { url: 'Profile', route: 'ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.PROFILE'},
        { url: 'Employment', route: 'ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.EMPLOYMENT'},
        { url: 'Contact', route: 'ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.CONTACT'},
        { url: 'Beneficiaries', route: 'ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.BENEFICIARIES'},
        { url: 'Tax', route: 'ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.TAXWITHHOLDING'},
        { url: 'Compensation', route: 'ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.COMPENSATION'},
        { url: 'PiuTaxDistribution', route: 'ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.PIUTAXDISTRIBUTION'},
        { url: 'Documents', route: 'ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.DOCUMENTS'}
    ];

    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider): void {
        // default route
        if(window.location.href.indexOf(clientBaseUrl) > -1)
        {
            var localStorageProfile = JSON.parse(window.localStorage["ngStorage-userProfileLocal"]);        
            let defaultRoute: string = '';
            for (let x of routeMapping) {
                if (localStorageProfile && localStorageProfile.accessibleMenus.indexOf(x.route) > -1) {
                    defaultRoute = x.url;
                    break;  // This will exit the loop once defaultRoute is set
                }
            }

            if(defaultRoute !== '') {        
                $urlRouterProvider.when("", defaultRoute);
            }
        }

        $stateProvider.state("Profile", {
            url: "/Profile",
            templateUrl: "/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.profile.html",
            controller: "adminParticipantProfileController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.PROFILE");
            }
        });

        $stateProvider.state("Employment", {
            url: "/Employment",
            templateUrl: "/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.employment.html",
            controller: "adminParticipantEmploymentController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.EMPLOYMENT");
            }
        });

        $stateProvider.state("Contact", {
            url: "/Contact",
            templateUrl: "/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.contact.html",
            controller: "adminParticipantContactController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.CONTACT");
            }
        });

        $stateProvider.state("Beneficiaries", {
            url: "/Beneficiaries",
            templateUrl: "/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.beneficiaries.html",
            controller: "adminParticipantBeneficiariesController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.BENEFICIARIES");
            }
        });

        $stateProvider.state("Tax", {
            url: "/Tax",
            templateUrl: "/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.tax.html",
            controller: "adminParticipantTaxController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.TAXWITHHOLDING");
            }
        });

        $stateProvider.state("Compensation", {
            url: "/Compensation",
            templateUrl: "/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.compensation.html",
            controller: "adminParticipantCompensationController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.COMPENSATION");
            }
        });

        $stateProvider.state("PiuTaxDistribution", {
            url: "/PiuTaxDistribution",
            templateUrl: "/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.piuTaxDistribution.html",
            controller: "admin.part.ctrl.piuTaxDistribution as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.PIUTAXDISTRIBUTION");
            }
        });

        $stateProvider.state("Documents", {
            url: "/Documents",
            templateUrl: "/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.documents.html",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.DOCUMENTS");
            }
        });
    }

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    participantsModule.config(routeConfig);
}
