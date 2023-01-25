module admin.participants {
    const routeConfig = ($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) => {
        //set default state

        // default route
        $urlRouterProvider.when("", "Profile");
        //$urlRouterProvider.otherwise("Profile");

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
