namespace Admin.Comms {
    const clientBaseUrl = "/Administration/Communication/Index";
    
    const routeMapping = [
        { url: 'DocumentLibrary', route: 'ADMINISTRATION.COMMUNICATIONS.DOCUMENTLIBRARY'},
        { url: 'NotificationCenter', route: 'ADMINISTRATION.COMMUNICATIONS.NOTIFICATIONCENTER'},
        { url: 'OnlineGrantCommunications', route: 'ADMINISTRATION.COMMUNICATIONS.ONLINEGRANTCOMMUNICATIONS'},
        { url: 'PreclearanceAttestation', route: 'ADMINISTRATION.COMMUNICATIONS.PRECLEARANCEATTESTATION'}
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
            
        $urlRouterProvider.when("/NotificationCenter", "NotificationCenter/Profile");

        // OGC routing
        $stateProvider.state("OnlineGrantCommunications",
            {
                url: "/OGC",
                templateUrl:
                    "/EM/Areas/Administration/Angular/Communications/OnlineGrantCommunications/admin.comms.tmpl.ogcMain.html",
                controller: "ogcMainController as ctrl",
                onEnter: () => {
                    currentContext.set('ADMINISTRATION.COMMUNICATIONS.ONLINEGRANTCOMMUNICATIONS');
                }
            });

        $stateProvider.state("OnlineGrantCommunications.Grants",
            {
                templateUrl:
                    "/EM/Areas/Administration/Angular/Communications/OnlineGrantCommunications/Grants/admin.comms.tmpl.grantsList.html",
                controller: "grantsList as ctrl",
                url: "/Grants/:grantPackageCode",
                params: {
                    grantPackageCode: null
                }
            });

        $stateProvider.state("OnlineGrantCommunications.SeedCapital",
            {
                templateUrl:
                    "/EM/Areas/Administration/Angular/Communications/OnlineGrantCommunications/SeedCapital/admin.comms.tmpl.seedCapitalList.html",
                controller: "seedCapitalList as ctrl",
                url: "/SeedCapital/:grantPackageCode",
                params: {
                    grantPackageCode: null
                }
            });

        // Notification routing
        $stateProvider.state("NotificationCenter",
            {
                url: "/NotificationCenter",
                templateUrl:
                    "/EM/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.tmpl.notificationMain.html",
                controller: "notificationMainController as ctrl",
                onEnter: () => {
                    currentContext.set('ADMINISTRATION.COMMUNICATIONS.NOTIFICATIONCENTER');
                }
            });

        $stateProvider.state("NotificationCenter.History",
            {
                url: "/History",
                views: {
                    "main@NotificationCenter": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.tmpl.history.html",
                        controller: "historyController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set('ADMINISTRATION.COMMUNICATIONS.NOTIFICATIONCENTER.HISTORY');
                }
            });

        $stateProvider.state("NotificationCenter.Profile",
            {
                url: "/Profile",
                views: {
                    "main@NotificationCenter": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.tmpl.profile.html",
                        controller: "notificationProfileController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set('ADMINISTRATION.COMMUNICATIONS.NOTIFICATIONCENTER.PROFILE');
                }
            });

        $stateProvider.state("NotificationCenter.Administration",
            {
                url: "/Administration",
                views: {
                    "main@NotificationCenter": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.tmpl.administration.html",
                        controller: "notificationAdministrationController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set('ADMINISTRATION.COMMUNICATIONS.NOTIFICATIONCENTER.ADMINISTRATION');
                }
            });

        $stateProvider.state("NotificationCenter.ActivationNotifications",
            {
                url: "/ActivationNotifications",
                views: {
                    "main@NotificationCenter": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.tmpl.activationNotifications.html",
                        controller: "activationNotificationsController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set('ADMINISTRATION.COMMUNICATION.NOTIFICATIONCENTER.ACTIVATIONNOTIFICATIONS');
                }
            });

        $stateProvider.state("NotificationCenter.NotificationStatus",
            {
                url: "/NotificationStatus",
                views: {
                    "main@NotificationCenter": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.tmpl.notificationStatus.html",
                        controller: "notificationStatusController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set('ADMINISTRATION.COMMUNICATION.NOTIFICATIONCENTER.NOTIFICATIONSTATUS');
                }
            });

        $stateProvider.state("NotificationCenter.AutomatedNotifications",
            {
                url: "/AutomatedNotifications",
                views: {
                    "main@NotificationCenter": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.tmpl.automatedNotifications.html",
                        controller: "automatedNotificationsController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set('ADMINISTRATION.COMMUNICATION.NOTIFICATIONCENTER.AUTOMATEDNOTIFICATIONS');
                }
            });


        $stateProvider.state("NotificationCenter.TemplateSetup",
            {
                url: "/TemplateSetup",
                views: {
                    "main@NotificationCenter": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.tmpl.templateSetup.html",
                        controller: "notificationTemplateSetupController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set('ADMINISTRATION.COMMUNICATION.NOTIFICATIONCENTER.AUTOMATEDNOTIFICATIONS');
                },
                onExit: () => {
                    //if tinymce editor is loaded, remove it on exit
                    tinymce.remove("#tinymcetextarea");
                }
            });

        // Document Library routing
        $stateProvider.state("DocumentLibrary",
            {
                url: "/DocumentLibrary",
                templateUrl: "/EM/Areas/Administration/Angular/Communications/DocLibrary/admin.comms.tmpl.docList.html",
                controller: "docLibraryCtrl as ctrl",
                onEnter: () => {
                    currentContext.set('ADMINISTRATION.COMMUNICATIONS.DOCUMENTLIBRARY');
                }
            });

        $stateProvider.state("DocumentLibrary.Details",
            {
                url: "/Details/:id",
                views: {
                    "docLibMain@DocumentLibrary": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Communications/DocLibrary/admin.comms.tmpl.docDetails.html",
                        controller: "docDetailCtrl as ctrl",
                        resolve: {
                            documentId: [
                                "$stateParams",
                                ($stateParams: ng.ui.IStateParamsService) => $stateParams.id
                            ]
                        }
                    }
                },
                onEnter: () => {
                    currentContext.set('ADMINISTRATION.COMMUNICATIONS.DOCUMENTLIBRARY.DETAILS');
                }
            });

        //Preclearance Attestation routing
        $stateProvider.state("PreclearanceAttestation",
            {
                url: "/PreclearanceAttestation",
                templateUrl:
                    "/EM/Areas/Administration/Angular/Communications/PreclearanceAttestation/admin.comms.tmpl.preclearanceAttestation.main.html",
                controller: "PreclearanceAttestationCtrl as ctrl",
                onEnter: () => {
                    currentContext.set('ADMINISTRATION.COMMUNICATIONS.PRECLEARANCEATTESTATION');
                }
            });
    }

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    commsModule.config(routeConfig);
}
