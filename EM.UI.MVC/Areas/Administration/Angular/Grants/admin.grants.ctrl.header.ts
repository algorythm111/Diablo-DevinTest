(function () {
    angular.module('admin.grants').controller('adminGrantsHeaderController', ctrlFn);

    ctrlFn.$inject = [
        "grantValidationService", "grantService", "uiAlertsService", "$confirm", "$scope", "$state", "$q",
        "validationService", "$uibModal", "$rootScope", "grantGateway", "$sessionStorage", "$localStorage", "$timeout",
        "customModalTemplateProvider"
    ];
    function ctrlFn(grantValidationService: GrantValidationService, grantService: GrantService, uiAlertsService, $confirm, $scope, $state, $q,
        validationService, $uibModal, $rootScope, grantGateway: GrantGateway, $sessionStorage, $localStorage, $timeout, customModalTemplateProvider: util.interfaces.ICustomModalTemplateProvider) {
        uiAlertsService.clearAlerts();

        var me = this;
        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        me.localStorage = $localStorage["userProfileLocal"];
        me.accessibleMenus = me.localStorage["accessibleMenus"];
        $rootScope.$state = $state;
        me.isNotIso = true;
        me.valService = grantValidationService;
        me.grantService = grantService;
        me.grantGateway = grantGateway;
        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        var readonlyMenus = me.localStorage["readOnlyMenusPerRole"];        
        me.readonlyMenu = false;
        if (angular.isDefined(readonlyMenus) &&
            readonlyMenus.length > 0 &&
            readonlyMenus.indexOf("ADMINISTRATION.TRANSACTIONS.TRANSACTIONLIST") > -1 ||
            readonlyMenus.indexOf("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS") > -1 ||
            readonlyMenus.indexOf("ADMINISTRATION.TRANSACTIONS.TRANSACTIONDETAILS.EXERCISEDETAILS") > -1) {
            me.readonlyMenu = true;
        }

        me.grantHeading = '';
        me.actionList = [];
        me.isPerformanceType = false;
        me.storage = $sessionStorage;
        me.currentState = $state;
        me.isGrantActionDisabled = false;
        me.disabledBtnClass = '';
        me.useExpandedSize = true;

        var pathArray = window.location.pathname.split('/');
        me.grantId = pathArray.pop();
        me.grantType = pathArray.pop();
        if (me.grantType === "PPIU") {
            me.grantType = "PIU";
        }
        $scope.detailForm = {};
        $scope.newGrantDetailsForm = {};
        $scope.performanceCyclesForm = {};

        // same variable used for process RS event and performance event
        $scope.selectedRecords = { rows: [] };

        me.clientBaseUrl = "/Administration/Grants/Detail/";
        me.needsRedirection = window.location.href.indexOf('#/') === -1 || window.location.href.indexOf('#') + 2 >= window.location.href.split('?')[0].length;
        me.query = window.location.href.split('?').length == 2 ? window.location.href.split('?')[1] : '';
        me.queryParams = this.query.split('&').reduce((params, pair) => {
            const [key, value] = pair.split('=');
            if (key) params[key] = value || true;
            return params;
        }, {}); 
        me.routeMapping = [
            { url: 'Profile', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.PROFILE' },
            { url: 'VestingSchedules', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.VESTINGSCHEDULES' },
            { url: 'HybridPerformance', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.HYBRIDPERFORMANCE', enabled:() => { return me.isHybridModel() && me.isPerformanceType} },
            { url: 'PerformanceEarning', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.PERFORMANCE', enabled:() => me.isPerformanceType },
            { url: 'CustomExpensingDate', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.CUSTOMEXPENSINGDATE', enabled:() => { return me.isCustomExpensingDateEnabled() } },
            { url: 'Overrides', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.OVERRIDES' },
            { url: 'Transactions', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.TRANSACTIONS' },
            { url: 'Cancellations', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.CANCELLATIONS' },
            { url: 'Documents', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.DOCUMENTS' },
            { url: 'Mobility', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.MOBILITY', enabled: () => me.isTaxGroupsEnabled() }
        ];
        me.bankingTitle = ($localStorage.userProfileLocal.configCompanyName?.toLowerCase() === "nextgen") ? "" : "Banking";
        me.isLongSharesEnabled = function () {
            return typeof $localStorage.userProfileLocal.enableLongShares === "boolean" &&
                $localStorage.userProfileLocal.enableLongShares;
        };

        me.isTaxGroupsEnabled = (): boolean => $localStorage.userProfileLocal.enabledTaxGroup;

        me.checkMPgoNext = function () {
            // if from was invalid and we never got market price, get it here before moving on. Allow 0 marketPriceAtAward for PIU as it is correct value
            if (!me.grantService.grant.marketPriceAtAward && !(me.grantService.grant.awardType === 'PIU' && me.grantService.grant.marketPriceAtAward === 0)) {
                var marketPricePromise = grantService
                    .getMarketPrice(me.grantService.grant.grantDate,
                        me.grantService.grant.planId,
                        me.grantService.grant.awardType);
                marketPricePromise.then(function (result) {
                    me.grantService.grant.marketPriceAtAward = result.value;
                });
                marketPricePromise.finally(function () {
                    me.persistAward(false);
                });
            } else {
                me.persistAward(false);
            }
        }
        me.nextStep = function () {
            if (me.currentState.includes("Grantees")) {
                    $state.go("Details");
            } else if (me.currentState.includes("Details")) {
                
                if (me.grantService.grant.isHybridModel) {
                    if (this.grantService.grant.vestingTemplateId > 0 && this.grantService.grant.planId > 0) {
                        $state.go("PerformanceCycles");
                    }
                    else {
                        $scope.$broadcast("manualValidation", true);
                    }
                }
                else {
                    me.checkMPgoNext();
                }
            } else if (me.currentState.includes("PerformanceCycles")) {                
                me.grantService.grant.performanceAwardType = 'Banking';
                me.checkMPgoNext();
            }
        }

        me.previousStep = function () {
            if (me.currentState.includes("Confirm")) {
                if (me.grantService.grant.isHybridModel) {
                    $state.go("PerformanceCycles");
                }
                else {
                    $state.go("Details");  
                }
            } else if (me.currentState.includes("PerformanceCycles")) {
                me.grantService.grant.performanceAwardType = 'Hybrid';
                $state.go("Details");         
            } else if (me.currentState.includes("Details")) {
                $state.go("Grantees");
            }
        }

        me.iso422Adjust = function () {

            // confirmation pop up
            var modalInstance = $uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Grants/admin.grants.modal.ISOProcessAdjustment.html',
                controller: 'adminISOProcessAdjustmentController',
                controllerAs: 'ctrl',
                size: 'medium'

            });

            modalInstance.result.then(function (adjustConfirmed) {

                uiAlertsService.clearAlerts();

                if (adjustConfirmed) {
                    let alert = {} as IAlert;
                    alert.type = "info";
                    alert.message = "Adjusting...";
                    uiAlertsService.addNewAlert(alert);

                    var adjustPromise = me.grantGateway.iso422Adjust(me.grantService.grant.id);
                    adjustPromise.then(function (result) {
                        uiAlertsService.clearAlerts();
                        alert.type = "success";
                        alert.message = result.value;
                        uiAlertsService.addNewAlert(alert);
                    }).catch(function () {
                        uiAlertsService.clearAlerts();
                        alert.type = "danger";
                        alert.message = 'Error splitting ISO';
                        uiAlertsService.addNewAlert(alert);
                    }).finally(function () {
                        me.grantService.isInitialized.initialized = false;
                        $scope.$broadcast("finishUpdatingInGrantsIndependentTab", true);
                    });

                }
            });

        };

        me.saveAwardAndExit = function () {
            if (me.grantService.grant.grantHasTerminationWithProration) {
                uiAlertsService.clearAlerts();
                let alert = {} as IAlert;
                alert.type = "danger";
                alert.message = "Prorations applied; modification of this screen is prohibited....";
                uiAlertsService.addNewAlert(alert);
                return false;
            }
            me.persistAward(true);
        }

        me.saveAwardWithoutExit = function () {
            if (me.grantService.grant.grantHasTerminationWithProration) {
                uiAlertsService.clearAlerts();
                let alert = {} as IAlert;
                alert.type = "danger";
                alert.message = "Prorations applied; modification of this screen is prohibited....";
                uiAlertsService.addNewAlert(alert);
                return false;
            }
            me.persistAward(false);
        }

        me.exit = function () {
            window.location.href = '/em/Administration/Grants/Index';
        }

        me.newOptionExercise = function () {

            // check if grant is expired to exercise
            if (angular.isDefined(me.grantService.grant.exerciseExpirationDate)) {
                var today = new Date();
                today.setHours(0, 0, 0, 0);
                me.grantService.grant.exerciseExpirationDate.setHours(0, 0, 0, 0);
                if (today.getTime() > me.grantService.grant.exerciseExpirationDate.getTime()) {

                    var hireDateFormatted = (me.grantService.grant.exerciseExpirationDate.getMonth() + 1) + '/' + me.grantService.grant.exerciseExpirationDate.getDate() + '/' + me.grantService.grant.exerciseExpirationDate.getFullYear();

                    let alert = {} as IAlert;
                    alert = {
                        type: "danger",
                        message: "Cannot create a new option exercise later than the exercise expiration date " + hireDateFormatted + "."
                    }
                    uiAlertsService.addNewAlert(alert);
                    return;
                }
            }

            me.storage["participant_id"] = Number(me.grantService.grant.equityHolder.id);
            me.storage["grant_id"] = Number(me.grantService.grant.id);
            me.storage["award_type"] = me.grantService.grant.awardType;
            window.location.href = "/em/Administration/Transactions/Index#/Transactions/EquityTransactions/NewTransaction";
        }

        me.newRSEvent = function () {
            window.location.href = "/em/Administration/Grants/ViewProcessEvents#/RS";
        }

        me.newPerformanceEvent = function () {
            window.location.href = "/em/Administration/Grants/ViewProcessEvents#/Performance";
        }

        me.newPiuEvent = function () {
            window.location.href = '/em/Administration/Grants/ViewProcessEvents#/ProfitInterest';
        }

        me.viewRelatedParticipant = function () {
            window.location.href = '/em/Administration/Participants/Detail/' + me.grantService.grant.equityHolder.id;
        }

        // init from mvc controller
        $scope.init = function(model) {
            $scope.getAwardType(model);
            me.redirectToTab();
        }

        $scope.getAwardType = function (model) {
            var pathArray = window.location.pathname.split('/');
            var grantId = pathArray.pop();
            // the second pop() will be PSSM, PSUB, PNQ..., so checking the first char to determine if awardType is performance
            var grantType = pathArray.pop();
            me.isPerformanceType = (grantType[0] === 'P' && grantType !== 'PIU') || grantType.substring(0, 2) === 'CP' || grantType === 'PPIU';

            me.grantService.assignAwardType(model.AwardType, me.isPerformanceType);
            me.grantService.grantId = grantId;
            me.isNotIso = model.AwardType !== 'ISO';

            var initPromises = me.grantService.initialize();
            if (initPromises) {
                $q.all(initPromises)
                    .then(function () {
                        me.grantHeading = me.grantService.grant.grantNumberWithPrefixAndSuffix;
                        
                        if (angular.isUndefined(me.grantService.grant.marketPriceAtAward)) {
                            var getMarketPricePromise = me.grantService
                                .getMarketPrice(me.grantService.grant.grantDate, me.grantService.grant.planId);
                            getMarketPricePromise.then(function (result) {
                                me.grantService.grant.marketPriceAtAward = result.value;
                                $scope.$broadcast('grantDataReady', true);

                            });
                            getMarketPricePromise.catch(function (err) {
                                uiAlertsService.clearAlerts();
                                uiAlertsService.createErrorAlert(err);
                            });
                            getMarketPricePromise.finally(function () {
                                me.grantService.isInitialized.initialized = true;
                            });
                        } else {
                            $scope.$broadcast('grantDataReady', true);
                        }

                        // store the latest saved data for view grant package
                        me.grantService.grantPackageModels = me.grantService.buildModelsForViewPackageModal();
                        var actionStatus = me.grantService.grant.grantActionStatus;
                        if (actionStatus === "Acknowledged" || actionStatus === "Accepted" || actionStatus === "Declined") {
                            me.grantService.isGrantActionDisabled = true;
                        }

                        // check if there is a grant package code and make 'view grant package' enabled or disabled
                        for (var i = 0, j = me.actionList.length; i < j; i++) {
                            if (me.actionList[i].displayName === "VIEW GRANT PACKAGE" && me.grantService.grant.grantPackageCode) {
                                me.actionList[i].disabled = false;
                            }
                        }

                        // set up shares granted / original shares granted string
                        me.grantService.grant.sharesOriginalGrantedLabel = "";
                        if (me.grantService.isOptionGrant(model.AwardType)) {
                            if (me.grantService.grant.originalSharesGranted && me.grantService.grant.sharesGranted !== me.grantService.grant.originalSharesGranted) {
                                me.grantService.grant.sharesOriginalGrantedLabel =
                                    parseFloat(me.grantService.grant.sharesGranted).toFixed(me.grantService.sharePrecision).toLocaleString() +
                                    " / " +
                                    parseFloat(me.grantService.grant.originalSharesGranted).toFixed(me.grantService.sharePrecision).toLocaleString();
                            }
                        } else {
                            if (me.grantService.grant.originalSharesAwarded && me.grantService.grant.sharesGranted !== me.grantService.grant.originalSharesAwarded) {
                                me.grantService.grant.sharesOriginalGrantedLabel =
                                    parseFloat(me.grantService.grant.sharesGranted).toFixed(me.grantService.sharePrecision).toLocaleString() +
                                    " / " +
                                    parseFloat(me.grantService.grant.originalSharesAwarded).toFixed(me.grantService.sharePrecision).toLocaleString();
                            }
                        }

                    }).catch((error) => {
                        if (error.status == "401") { me.exit(); }
                    });
            }
        }

        me.redirectToTab = function() {
            if(window.location.href.indexOf(me.clientBaseUrl) > -1 && me.needsRedirection)
            {
                for (let x of me.routeMapping) {
                    if ((x.enabled === undefined || x.enabled()) && $localStorage?.userProfileLocal?.accessibleMenus?.indexOf(x.route) > -1) {
                        $state.go(x.url, me.queryParams);
                        break;  // Navigate to First Route
                    }
                }
            }
        }

        me.cancelReplaceGrant = function () {
            var uibModalInsance = $uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/Grants/admin.grants.modal.cancelReplaceGrantModification.html",
                controller: "adminGrantsCancelReplaceModificationController",
                controllerAs: "ctrl",
                size: "xl",
                backdrop: 'static',
                keyboard: false
            });

            uibModalInsance.result.then(function (replacedSuccessful) {
                if (replacedSuccessful) {
                    grantService.isInitialized.initialized = false;
                    $scope.getAwardType({ AwardType: me.grantService.grant.awardType });
                }
            });
        };



        me.actionList = [
            {
                displayName: "Save",
                action: me.saveAwardWithoutExit,
                disabled: false,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: me.saveAwardAndExit,
                disabled: false,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: me.exit,
                disabled: false
            },
            {
                displayName: "New Option Exercise",
                action: me.newOptionExercise,
                disabled: ["ISO", "PNQ", "NQSO", "CSAR", "SSAR"].indexOf(me.grantType) === -1,
                safeForReadOnly: false,
                hide: me.readonlyMenu
            },
            {
                displayName: "New RS Event",
                action: me.newRSEvent,
                safeForReadOnly: false,
                hide: me.readonlyMenu,
                disabled: ["PIU"].indexOf(me.grantType) === -1,
            },
            {
                displayName: "New Performance Event",
                action: me.newPerformanceEvent,
                disabled: ["PSS", "PSSM", "PSSB", "PSU", "PSUM", "PSUB", "PSUH", "CPSU", "CPSUM", "CPSUB", "CPSUH" , "PIU"]
                    .indexOf(me.grantType) ===
                    -1,
                safeForReadOnly: false,
                hide: me.readonlyMenu
            },
            {
                displayName: "New PIU Event",
                action: me.newPiuEvent,
                safeForReadOnly: false,
                hide: me.readonlyMenu || !me.grantService.showPIU,
                disabled: "PIU" !== me.grantType,
            },
            {
                displayName: "View Participant Record",
                action: me.viewRelatedParticipant
            },
            {
                displayName: "ISO 422 Adjustment",
                action: me.iso422Adjust,
                disabled: false,
                hide: me.isNotIso,
                safeForReadOnly: false
            },
            {
                displayName: "View Grant Package",
                action: viewGrantPackage,
                disabled: true,
                hide: me.accessibleMenus.indexOf("ADMINISTRATION.DOCUMENTMANAGEMENT") > -1,
            },
            {
                displayName: "Cancel/Replace Grant",
                action: me.cancelReplaceGrant,
                disabled: true,
                safeForReadOnly: false
            }
        ] as uic.types.ICallbackAction[];


        function viewGrantPackage() {

            var packageCodeId = 0;

            // find the pacakge code id
            for (var i = 0, j = grantService.awardOptions.grantPackageCodes.length; i < j; i++) {
                if (grantService.awardOptions.grantPackageCodes[i].value === grantService.grant.grantPackageCode) {
                    packageCodeId = grantService.awardOptions.grantPackageCodes[i].id;
                    break;
                }
            }
            // confirmation pop up
            var modalInstance = $uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Grants/admin.grants.modal.viewGrantPackage.html',
                controller: 'adminGrantsViewGrantPackageController',
                controllerAs: 'ctrl',
                //backdrop: 'static',
                //keyboard: false,
                size: 'medium',
                resolve: {
                    packageCodeId: function () {
                        return packageCodeId;
                    }
                }
            });

            modalInstance.result.then(function () {
                // close callback
            }, function () {
                // dismiss callback

                if (me.grantService.grantPackageModels.shouldUpdatePackageData) {
                    me.grantService.grant.grantActionStatus = me.grantService.grantPackageModels.grantActionStatus;
                    me.grantService.grant.grantActionStatusChangedBy = me.grantService.grantPackageModels.grantActionStatusChangedBy;
                    me.grantService.grant
                        .grantActionStatusChangedByName = me.grantService.grantPackageModels
                            .grantActionStatusChangedByName;
                    me.grantService.grant.grantActionStatusChangedByDate = me.grantService.grantPackageModels.grantActionStatusChangedByDate;
                    me.grantService.grant.specialInstructions = me.grantService.grantPackageModels.specialInstructions;
                    me.grantService.isGrantActionDisabled = true;
                }
            });
        }

        $scope.$watch(function () {
            return me.grantService.grant;
        },
            function () {
                me.actionList.forEach(function (action) {
                    if (me.localStorage.roleId === 32) {
                        if (action.displayName === "CANCEL/REPLACE GRANT") {
                            action.hide = true;
                        }
                    }
                    if (me.safeForReadOnly) {
                        if (action.displayName === "NEW OPTION EXERCISE") {
                            me.disabled = me.grantService.grant.exercisableShares === 0;
                        }
                        if (action.displayName === "NEW RS EVENT") {
                            action.disabled = ["RSA", "RSU", "CRSU", "RSP"].indexOf(me.grantType) === -1;
                        }
                        if (action.displayName === "NEW PERFORMANCE EVENT") {
                            action.disabled = [
                                "PNQ", "PSS", "PSSM", "PSSB", "PSU", "PSUM", "PSUB", "PSUH", "CPSU", "CPSUM", "CPSUB", "CPSUH"
                            ]
                                .indexOf(me.grantType) ===
                                -1;
                        }
                        if (action.displayName === "CANCEL/REPLACE GRANT") {
                            action.disabled = (me.grantService.grant.grantStatus !== "Active" && me.grantService.grant.grantStatus !== "Inactive") ||
                                (me.grantService.grant.linkedRegrant && me.grantService.grant.linkedRegrant !== "null");
                        }
                    }

                    if (action.displayName === "VIEW GRANT PACKAGE") {
                        action.disabled = me.grantService.grant.grantPackageCode ? false : true;
                    }

                });
            });

        $scope.$watch(function () {
            return me.isNotIso;
        },
            function () {
                me.actionList.forEach(function (action) {
                    if (action.displayName.toUpperCase() === "ISO 422 ADJUSTMENT") {
                        action.hide = me.isNotIso;
                        action.disabled = $localStorage.userProfileLocal.securityLevel < 2;
                    }
                });
            });

        $scope.initForNewGrant = function () {
            me.grantService.initializeForNewGrant();
            me.grantHeading = 'New Grant';
            me.actionList = [
                {
                    displayName: "Confirm & Save",
                    action: me.saveAwardAndExit
                },
                {
                    displayName: "Exit without Saving",
                    action: me.exit
                }
            ];
        }

        me.preProcessSelectedEventsForRS = function () {
            uiAlertsService.clearAlerts();

            let willCreateLots = false;
            // see sp_ems_rste_create_event_ext ~line 437 if InEventType in ('NV', 'DR', 'RSUREVestWRel') then ... pkg_ems_long_shares.INSERT_LOT
            switch (me.grantService.processAward.rsTaxEventTypeCode) {
                case "NV":              // Vest with Release
                case "DR":              // Deferred Released
                case "RSUREVestWRel":   // RSU/DSU - Retirement Vest With Release
                    willCreateLots = me.isLongSharesEnabled();
                    break;

                default:
                    willCreateLots = false;
                    break;
            }

            if (willCreateLots) {
                // Display a confirmation message to create lot for new RS release event.
                $confirm({
                    text: `Share lots will be created. Lots must be pushed to broker for allocation to participants' accounts. <br /><br /> \
                           <em><strong>Warning:</strong> Lots that are not pushed will result in shares not being made available to the participant(s).</em>` },
                    { size: "sm", template: customModalTemplateProvider.template })
                    .then(function () {
                        me.processSelectedEventsForRS();
                    });
            } else {
                me.processSelectedEventsForRS();
            }
        }

        me.processSelectedEventsForRS = function () {

            uiAlertsService.clearAlerts();

            me.grantService.isInitialized.intialized = false; //TODO: fix misspelling

            const alert = {
                type: 'info',
                message: 'Processing selected records....'
            }
            uiAlertsService.addNewAlert(alert);

            const awards = [];

            $scope.selectedRecords.rows.forEach(function (row) {
                // Doesn't add duplicate id's because it will cause issues with save process
                let idFound = false;
                for (let i = 0; i < awards.length; i++) {
                    if (awards[i].id === row.id && awards[i].eventDate === row.vestDate) {
                        idFound = true;
                        break;
                    }
                }
                if (!idFound) {
                    const divequivalentsids = $scope.selectedRecords.rows.filter(item => item.id === row.id).map(item => item.divEquivalentsId)
                        .filter((value, index, self) => self.indexOf(value) === index);
                    const award = { id: row.id, eventDate: row.vestDate, divequivalentsids: divequivalentsids };
                    awards.push(award);
                }
            });
            me.grantService.processInterimSelectedAward.awards = awards;

            const savePromise = me.grantService.processAwardsForRS(me.grantService.processInterimSelectedAward);
            savePromise.then(function (result) {
                if (result.successful) {
                    alert.type = 'success';
                    alert.message = 'Processed records successfully.';
                    // totango tracking
                    if (useTotango) {
                        totango.track("Processing Tax Events - Restricted Stock", totangoModules.grant);
                    }
                } else {
                    alert.type = 'warning';
                    alert.message = 'Unable to process the selected records.';
                }

                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                $scope.selectedRecords.rows = [];

                // confirmation pop up
                $uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/Grants/admin.grants.modal.rsEventConfirm.html',
                    controller: 'adminGrantsRSEventConfirmController',
                    controllerAs: 'ctrl',
                    backdrop: 'static',
                    keyboard: false,
                    size: 'sm',
                    resolve: {
                        eventType: function () {
                            return 'RSU';
                        },
                        processedType: function () {
                            return 'Tax';
                        },
                        eventsProcessed: function () {
                            return result.taxEventsProcessed;
                        },
                        rsuDeferralsProcessed: function () {
                            return result.rsuDeferralsProcessed;
                        },
                        securityIssuesProcessed: function () {
                            return result.securityIssuesProcessed;
                        },
                        showingExtraInfo: function () {
                            return true;
                        },
                        isPiu: function () {
                            return false;
                        }
                    }
                });
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts(alert);
                uiAlertsService.createErrorAlert(err);
                me.grantService.isInitialized.intialized = true;
            });

            savePromise.finally(function () {
                me.grantService.isInitialized.intialized = true;
            });
        }

        function processPerfEvents() {
            uiAlertsService.clearAlerts();

            me.grantService.isInitialized.intialized = false;

            let alert = {
                type: 'info',
                message: 'Processing selected records....'
            }
            uiAlertsService.addNewAlert(alert);

            me.grantService.processPerformanceAward.awards = $scope.selectedRecords.rows;
            let validData = true;
            me.grantService.processPerformanceAward.awards.forEach(function (item) {
                if (me.grantService.processPerformanceAward.overrideAcctEffectiveDateType === 2) {
                    if (me.grantService.processPerformanceAward.overrideAcctEffectiveDate) {
                        if (me.grantService.processPerformanceAward.overrideAcctEffectiveDate < new Date(item.vestDate)) {
                            uiAlertsService.clearAlerts();
                            alert = {
                                type: 'danger',
                                message: 'Accounting Effective Date should be greater than or equal to Vest Date.'
                            }
                            uiAlertsService.addNewAlert(alert);
                            validData = false;
                            me.grantService.isInitialized.intialized = true;
                        }
                    } else {
                        uiAlertsService.clearAlerts();
                        alert = {
                            type: 'danger',
                            message: 'Override Date must be selected.'
                        }
                        uiAlertsService.addNewAlert(alert);
                        validData = false;
                        me.grantService.isInitialized.intialized = true;
                    }
                }
            });
            if (!validData) {
                return;
            }
           
            const savePromise = me.grantService.processPerfEvents(me.grantService.processPerformanceAward, me.grantService.selectedEventType, me.grantService.selectedModel, me.grantService.performanceFactor, me.grantService.overridecancellationDate);
            savePromise.then(function (result) {
                if (result.successful) {
                    alert.type = 'success';
                    alert.message = 'Processed records successfully.';
                    // totango tracking
                    if (useTotango) {
                        totango.track("Processing Tax Events - Performance Awards", totangoModules.grant);
                    }
                } else {
                    alert.type = 'warning';
                    alert.message = 'Unable to process the selected records.';
                }

                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                $scope.selectedRecords.rows = [];

                // set up variables for modal
                // since the promise result is successful, one of them must be great than 0 and the other two are 0.
                let eventsProcessedNum;
                let processedType;
                let showingExtraInfo = true;

                if (result.taxEventsProcessed) {
                    eventsProcessedNum = result.taxEventsProcessed;
                    processedType = 'Tax';
                } else if (result.bankingEventsProcessed) {
                    eventsProcessedNum = result.bankingEventsProcessed;
                    processedType = me.bankingTitle;
                    showingExtraInfo = false;
                } else {
                    eventsProcessedNum = result.performanceNqVestingEventProcessed;
                    processedType = 'Performance NQ Vesting';
                    showingExtraInfo = false;
                }

                // confirmation pop up
                $uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/Grants/admin.grants.modal.rsEventConfirm.html',
                    controller: 'adminGrantsRSEventConfirmController',
                    controllerAs: 'ctrl',
                    backdrop: 'static',
                    keyboard: false,
                    size: 'sm',
                    resolve: {
                        eventType: function () {
                            return 'PSU';
                        },
                        processedType: function () {
                            return processedType;
                        },
                        eventsProcessed: function () {
                            return eventsProcessedNum;
                        },
                        rsuDeferralsProcessed: function () {
                            return result.rsuDeferralsProcessed;
                        },
                        securityIssuesProcessed: function () {
                            return result.securityIssuesProcessed;
                        },
                        showingExtraInfo: function () {
                            return showingExtraInfo;
                        },
                        isPiu: function () {
                            return false;
                        }
                    }
                });
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts(alert);
                uiAlertsService.createErrorAlert(err);
                me.grantService.isInitialized.intialized = true;
            });

            savePromise.finally(function () {
                me.grantService.isInitialized.intialized = true;
            });
        }

        me.processSelectedEventsForPerformance = function () {
            let willCreateLots = false;
            switch (me.grantService.processPerfAwardFilters.performanceEventType) {
                case 2: // Vest with release
                case 5: // Deferred released
                    willCreateLots = me.isLongSharesEnabled();
                    break;
                default:
                    willCreateLots = false;
                    break;
            }
            if (willCreateLots) {
                // Display a confirmation message to create lot for new perf.
                $confirm({
                    text: `Share lots will be created. Lots must be pushed to broker for allocation to participant's accounts. <br /><br /> \
                           <em><strong>Warning:</strong> Lots that are not pushed will result in shares not being made available to the participant(s).</em>` },
                    { size: "sm", template: customModalTemplateProvider.template })
                    .then(function () {
                        processPerfEvents();
                    });
            } else {
                processPerfEvents();
            }
        }

        me.processSelectedEventsForPiu = function () {
            uiAlertsService.clearAlerts();

            me.grantService.isInitialized.intialized = false;

            var alert = {
                type: 'info',
                message: 'Processing selected records....'
            }
            uiAlertsService.addNewAlert(alert);

            var validData = true;
            if ([0, 5].indexOf(me.grantService.selectedEventType) >= 0) {
                var awards = [];
                $scope.selectedRecords.rows.forEach(function (row) {
                    // Doesn't add duplicate id's because it will cause issues with save process
                    var idFound = false;
                    for (var i = 0; i < awards.length; i++) {
                        if (awards[i].id === row.id && awards[i].eventDate === row.vestDate) {
                            idFound = true;
                            break;
                        }
                    }
                    if (!idFound) {
                        var award = { id: row.id, eventDate: row.vestDate };
                        awards.push(award);
                    }
                });
                me.grantService.processInterimSelectedAward.awards = awards;
            } else if ([1, 2, 3, 4, 7].indexOf(me.grantService.selectedEventType) >= 0) {
                me.grantService.processPerformanceAward.awards = $scope.selectedRecords.rows;
                me.grantService.processPerformanceAward.awards.forEach(function (item) {
                    if (me.grantService.processPerformanceAward.overrideAcctEffectiveDateType === 2) {
                        if (me.grantService.processPerformanceAward.overrideAcctEffectiveDate) {
                            if (me.grantService.processPerformanceAward.overrideAcctEffectiveDate < new Date(item.vestDate)) {
                                uiAlertsService.clearAlerts();
                                alert = {
                                    type: 'danger',
                                    message: 'Accounting Effective Date should be greater than or equal to Vest Date.'
                                }
                                uiAlertsService.addNewAlert(alert);
                                validData = false;
                                me.grantService.isInitialized.intialized = true;
                            }
                        } else {
                            uiAlertsService.clearAlerts();
                            alert = {
                                type: 'danger',
                                message: 'Override Date must be selected.'
                            }
                            uiAlertsService.addNewAlert(alert);
                            validData = false;
                            me.grantService.isInitialized.intialized = true;
                        }
                    }
                });
            } else if (me.grantService.selectedEventType === 6) {
                me.grantService.processInterimSelectedAward.awards = $scope.selectedRecords.rows;
            }

            if (validData) {
                var savePromise;

                if ([0, 5].indexOf(me.grantService.selectedEventType) >= 0) {
                    savePromise = me.grantService.processPiuEvents(me.grantService.processInterimSelectedAward);
                } else if ([1, 2, 3, 4, 7].indexOf(me.grantService.selectedEventType) >= 0) {
                    savePromise = me.grantService.processPerfPiuEvents(me.grantService.processPerformanceAward,
                        me.grantService.selectedEventType,
                        me.grantService.processEventsFilters.performanceModel,
                        me.grantService.processEventsFilters.performanceFactor);
                } else {
                    savePromise = me.grantService.processPiuRepurchase(me.grantService.processInterimSelectedAward);
                }

                savePromise.then(function (result) {
                    if (result.successful) {
                        alert.type = 'success';
                        alert.message = 'Processed records successfully.';
                        // totango tracking
                        if (useTotango) {
                            totango.track("Processing Tax Events - Profits Interest", totangoModules.grant);
                        }
                    } else {
                        alert.type = 'warning';
                        alert.message = 'Unable to process the selected records.';
                    }

                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);

                    if (!result.successful) {
                        return;
                    }

                    $scope.selectedRecords.rows = [];

                    // set up variables for modal
                    // since the promise result is successful, one of them must be great than 0 and the other two are 0.
                    var eventsProcessedNum;
                    var processedType;
                    var showingExtraInfo = true;
                    var eventType = '';

                    if (result.taxEventsProcessed) {
                        eventsProcessedNum = result.taxEventsProcessed;
                        processedType = 'Tax';
                    } else if (result.bankingEventsProcessed) {
                        eventsProcessedNum = result.bankingEventsProcessed;
                        processedType = me.bankingTitle;
                        showingExtraInfo = false;
                    } else if (result.piuPerformanceTrueUpEventProcessed) {
                        eventsProcessedNum = result.piuPerformanceTrueUpEventProcessed;
                        processedType = 'Performance True Up';
                        showingExtraInfo = false;
                    } else { //result.recordsChanged is greater than 0
                        eventsProcessedNum = result.recordsChanged;
                        processedType = 'PIU Repurchase';
                        showingExtraInfo = false;
                    }

                    // confirmation pop up
                    $uibModal.open({
                        templateUrl: '/em/Areas/Administration/Angular/Grants/admin.grants.modal.rsEventConfirm.html',
                        controller: 'adminGrantsRSEventConfirmController',
                        controllerAs: 'ctrl',
                        backdrop: 'static',
                        keyboard: false,
                        size: 'sm',
                        resolve: {
                            eventType: function () {
                                return eventType;
                            },
                            processedType: function () {
                                return processedType;
                            },
                            eventsProcessed: function () {
                                return eventsProcessedNum;
                            },
                            rsuDeferralsProcessed: function () {
                                return result.rsuDeferralsProcessed;
                            },
                            securityIssuesProcessed: function () {
                                return result.securityIssuesProcessed;
                            },
                            showingExtraInfo: function () {
                                return showingExtraInfo;
                            },
                            isPiu: function () {
                                return true;
                            }
                        }
                    });
                });
                savePromise.catch(function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                    me.grantService.isInitialized.intialized = true;
                });

                savePromise.finally(function () {
                    me.grantService.isInitialized.intialized = true;
                });
            }
        }

        $scope.initForViewProcessEvents = function () {
            $rootScope.$on('$stateChangeStart', function (event, toState, fromState) {
                var stateName = toState.name;

                if (stateName === 'RS') {
                    me.title = "Process Vesting, Deferral, and Tax Events for RS";
                    me.grantService.initForRSViewProcessEvents();

                    // temp fix to trigger angular model update
                    for (var i = me.actionList.length - 1; i >= 0; i--) {
                        me.actionList.splice(i, 1);
                    }

                    me.actionList.push(
                        {
                            displayName: "PROCESS SELECTED",
                            action: me.preProcessSelectedEventsForRS,
                            disabled: true
                        }
                    );
                    me.actionList.push(
                        {
                            displayName: "EXIT WITHOUT SAVING",
                            action: me.exit
                        }
                    );


                } else if (stateName === 'Performance') {
                    me.title = "Process Performance Events";
                    me.grantService.initForPerformanceEvents();

                    for (var j = me.actionList.length - 1; j >= 0; j--) {
                        me.actionList.splice(j, 1);
                    }

                    me.actionList.push({
                        displayName: "PROCESS SELECTED",
                        action: me.processSelectedEventsForPerformance,
                        disabled: true
                    });

                    me.actionList.push({
                        displayName: "EXIT WITHOUT SAVING",
                        action: me.exit
                    });

                } else if (stateName === 'ProfitInterest') {
                    me.title = "Process PIU Events";
                    me.grantService.initPiuEvents();

                    for (var j = me.actionList.length - 1; j >= 0; j--) {
                        me.actionList.splice(j, 1);
                    }

                    me.actionList.push({
                        displayName: "PROCESS SELECTED",
                        action: me.processSelectedEventsForPiu,
                        disabled: true
                    });

                    me.actionList.push({
                        displayName: "EXIT WITHOUT SAVING",
                        action: me.exit
                    });
                }
            });
        }


        function openGrantConfirmModal(newGrantDTO, newGrants, selectedPlan, selectedTemplate) {

            // new grant confirmation pop up
            var params = {
                newGrants: newGrants,
                selectedPlan: selectedPlan,
                selectedTemplate: selectedTemplate,
                awardLabels: newGrantDTO.awardLabels,
                grantType: newGrantDTO.awardType,
                planId: newGrantDTO.planId
            };
            $state.go("Confirm", params);
        };

        me.persistAward = function (shouldExitAfterwards) {

            var alert = { type: "", message: "" };
            var isValid = null;
            var grant = me.grantService.grant;
            var grantType = grant.awardType;

            // save new grant details and check isValid
            if (me.grantHeading === 'New Grant') {

                uiAlertsService.clearAlerts();

                //validations
                isValid = me.valService.validationContext.isValidGranteesTab &&
                    me.valService.validationContext.newGrantDetailsForm &&
                    (me.grantService.grant.isHybridModel ? me.valService.validationContext.performanceCyclesForm : true);

                //by using setHours(0,0,0,0), we will only compare date month and year, not seconds.
                if (grant.grantDate) {
                    grant.grantDate.setHours(0, 0, 0, 0);
                } else {
                    isValid = false;
                }

                var isValidAccountingCreateDate = false;
                if (grant.accountingCreateDate) {
                    grant.accountingCreateDate.setHours(0, 0, 0, 0);
                    isValidAccountingCreateDate = grant.accountingCreateDate.getTime() >= grant.grantDate.getTime();
                } else {
                    isValid = false;
                }


                if (!isValid) {
                    alert.message = me.valService.validationContext.mobilityEffectiveDates 
                       ? "There are missing fields required for save. See the tabs and fields indicated below."
                       : "Mobility tax items have overlapping dates. Please adjust before continuing.";
                } else if (!isValidAccountingCreateDate) {
                    alert.message = "Accounting create date cannot be prior to Grant Date.";
                } else if (grant.sharesGranted <= 0) {
                    alert.message = "Shares Granted must be greater than 0.";
                } else if ((grantType === 'ISO' || grantType === 'NQSO' || grantType === 'SSAR' || grantType === 'CSAR' || grantType === 'PNQ') && grant.grantPrice <= 0) {
                    alert.message = "Grant Price must be greater than 0.";
                } else if ((grantType === 'ISO' || grantType === 'NQSO' || grantType === 'SSAR' || grantType === 'CSAR' || grantType === 'PNQ') && me.grantService.isMultiCurrencyEnabled && grant.grantPriceInput?.value <= 0) {
                    alert.message = "Grant Price Input must be greater than 0.";
                } else if ((grantType !== 'ISO' && grantType !== 'NQSO' && grantType !== 'SSAR' && grantType !== 'CSAR' && grantType !== 'PNQ' && grantType !== 'PIU') && grant.marketPriceAtAward <= 0) {
                    alert.message = "Market Price at Grant must be greater than 0.";
                } else if (grantType === 'PIU' && (grant.marketPriceAtAward < 0 || grant.marketPriceAtAward >= 999999)) {
                    alert.message = "Market Price at Grant must be greater than or equal to 0 and less than 999999.";
                } else if ((grantType === 'PSS' || grantType === 'PSU' || grantType === 'CPSU') && grant.performanceAwardType === 'Multiplier') {

                    if (grant.minimumPerformanceFactor < 0 || grant.minimumPerformanceFactor > 9999) {
                        alert.message = "Minimum Performance Factor must be greater than or equal to 0, and less than or equal to 9999.";
                    }
                    else if (grant.maximumPerformanceFactor <= 0 || grant.maximumPerformanceFactor > 9999) {
                        alert.message = "Maximum Performance Factor must be greater than 0, and less than or equal to 9999.";
                    }
                    else if (grant.minimumPerformanceFactor >= grant.maximumPerformanceFactor) {
                        alert.message = "Minimum Performance Factor must be less than Maximum Performance Factor.";
                    }
                }
                else if (grantType === 'ISO' && isAnyNonemployee()) {
                    alert.message = "ISO cannot be granted to a non-employee. Please re-select participant(s).";
                }
                else if (grantType === 'PIU' && !me.grantService.enablePiu) {
                    alert.message = "The selected plan prohibits PIUs. In order to select PIU as the grant type, select a plan that allows PIUs.";
                }
                else if (grantType === 'PIU' && !me.grantService.piuPlanDistributionMethod) {
                    alert.message = "PIU Settings must be completed for the selected Stock Incentive Plan (Plan Settings) before a PIU grant can be issued from the plan";
                }


                if (isValid && isValidAccountingCreateDate && alert.message.length === 0) {

                    var newGrantDTO = angular.copy(grant);
                    newGrantDTO.isSelectedToCreate = true;
                    var newGrants = [];
                    me.grantService.preselectedGrantees.rows.forEach(function (equityHolder) {
                        newGrantDTO.equityHolder = angular.copy(equityHolder);
                        newGrants.push(angular.copy(newGrantDTO));
                    });

                    var selectedPlan = me.grantService.awardOptions.plans.filter(plan => plan.id === newGrantDTO.planId).at(0).name;
                    var selectedTemplate = _.findWhere<any>(me.grantService.awardOptions.vestingTemplates, { 'id': newGrantDTO.vestingTemplateId }).scheduleName;

                    if (grantType === 'ISO') {
                        var promise = me.grantService.getGrantPriceForISO(newGrants);
                        promise.then(function (result) {

                            if (!result.successful) {
                                alert.type = 'warning';
                                alert.message = 'Unable to process the selected records.';
                            }

                            // update grant price for 10% owner and validation message
                            var grantprices = me.grantService.propToArray(result.grantPrices);

                            newGrants.forEach(function (newGrant) {
                                if (newGrant.equityHolder.equityHolderCompanyInfo.isOver10PercentOwner) {
                                    grantprices.forEach(function (grantPrice) {
                                        if (newGrant.equityHolder.id == grantPrice.id) {
                                            newGrant.grantPrice = grantPrice.value;
                                            newGrant.validationMessage = "ISO grant price has been adjusted for 10% owner.";
                                        }
                                    });
                                }
                            });

                            openGrantConfirmModal(newGrantDTO, newGrants, selectedPlan, selectedTemplate);
                        });
                    } else {
                        openGrantConfirmModal(newGrantDTO, newGrants, selectedPlan, selectedTemplate);
                    }
                } else {
                    me.valService.validationContext.persistTabErrors = true;
                    alert.type = "danger";
                    uiAlertsService.addNewAlert(alert);
                    me.valService.validationContext
                        .isValidGranteesTab = me.grantService.preselectedGrantees.rows.length > 0;
                    $scope.$broadcast("manualValidation", true);
                }
            } else {
                grant.sharesGranted = (grant.transferIn > 0 && grant.sharesGranted === 0) ? grant.transferIn : grant.sharesGranted;
                uiAlertsService.clearAlerts();
                // validation before update
                isValid = me.valService.validationContext.isValid();
                me.grantService.isInitialized.initialized = false;
                if (!isValid) {
                    uiAlertsService.clearAlerts();
                    me.valService.validationContext.persistTabErrors = true;
                    alert.type = "danger";
                    alert.message = me.valService.validationContext.mobilityEffectiveDates
                       ? "There are missing fields required for save. See the tabs and fields indicated below."
                       : "Mobility tax items have overlapping dates. Please adjust before continuing.";
                    uiAlertsService.addNewAlert(alert);
                    $scope.$broadcast("manualValidation", true);

                    me.grantService.isInitialized.initialized = true;
                    return;
                }
                
                if (me.grantService.grantAttributes && me.grantService.grantAttributes.length > 0) {
                    const modifiedAttr = validateGrantAttributes(me.grantService.originalGrantAttributes, me.grantService.grantAttributes);
                    me.grantService.grant.grantAttributes = modifiedAttr?.map(grantAttribute => {
                        return {
                            attributeId: grantAttribute.attributeId,
                            value: grantAttribute.dataTypeId === me.grantService.grantAttributeDataType.Date && grantAttribute.value != null ? moment(grantAttribute.value).format('MM/DD/YYYY') :grantAttribute.value
                        };
                    });
                }

                alert.message = "";

                // check if any pre-existing grants had invalid election of "withhold to Cover" for the taxable event
                var foundInvalid = false;
                if (grant.awardProcessingDefaults) {
                    grant.awardProcessingDefaults.forEach(function (item) {
                        if (item.electionMethod === "Withhold to Cover" && item.taxPaymentMethod === undefined) {
                            var message =
                                "Tax Event '" + item.taxEvent + "' had a previously invalid selection. Please choose a valid selection and try your save again.";
                            uiAlertsService.addNewAlert({ type: "danger", message: message });
                            foundInvalid = true;
                        }
                    });
                }
                if (foundInvalid) {
                    me.grantService.isInitialized.initialized = true;
                    return;
                }

                if (grantType === 'ISO' || grantType === 'NQSO' || grantType === 'SSAR' || grantType === 'CSAR' || grantType === 'PNQ') {

                    if (grant.sharesGranted < 0 || grant.sharesGranted >= 999999999999) {
                        alert.message = "Share Granted must be greater than or equal to 0 and less than or equal to 999999999999.";
                    } else if (grant.grantPrice <= 0 || grant.grantPrice >= 999999) {

                        alert.message = "Grant Price must be greater than 0 and less than or equal to 999999.";
                    }
                }
                else if (grantType === 'PSUM' || grantType === 'PSUB' || grantType === 'PSSM' || grantType === 'PSSB' || grantType === 'CPSUM' || grantType === 'CPSUB') {
                    if (grant.minimumPerformanceFactor < 0 || grant.minimumPerformanceFactor > 9999) {
                        alert.message = "Minimum Performance Factor must be greater than or equal to 0, and less than or equal to 9999.";

                    }
                    else if (grant.maximumPerformanceFactor <= 0 || grant.maximumPerformanceFactor > 9999) {
                        alert.message = "Maximum Performance Factor must be greater than 0, and less than or equal to 9999.";
                    }
                    else if (grant.minimumPerformanceFactor >= grant.maximumPerformanceFactor) {
                        alert.message = "Minimum Performance Factor must be less than Maximum Performance Factor.";
                    }
                }
                else if (grantType === 'PIU' && me.grantService.isPerformanceTrueupProcessed) {
                    var repurchaseDate;
                    var distributedDate;
                    if (grant.repurchases) {
                        grant.repurchases.forEach(function (item) {
                            repurchaseDate = new Date(item.repurchaseDate);
                        });
                    }
                    if (grant.taxableEvents) {
                        grant.taxableEvents.forEach(function (item) {
                            distributedDate = new Date(item.processedEventDate);
                        });
                    }

                    var message = '';
                    if (grant.piuPerformanceTrueUpProcessedDate < me.grantService.grantLastVestDate) {
                        message = "Performance True Up processed date must be greater than or equal to vest date " + me.grantService.grantLastVestDate.toLocaleDateString();
                    }
                    else if (repurchaseDate !== null && grant.piuPerformanceTrueUpProcessedDate > repurchaseDate) {
                        message = 'Performance True Up processed date must be less than or equal to repurchase date ' + repurchaseDate.toLocaleDateString();
                    }
                    else if (distributedDate !== null && grant.piuPerformanceTrueUpProcessedDate > distributedDate) {
                        message = 'Performance True Up processed date must be less than or equal to distribution date ' + distributedDate.toLocaleDateString();
                    }

                    alert.message = message;
                }
                else if (grantType !== 'ISO' && grantType !== 'NQSO' && grantType !== 'SSAR' && grantType !== 'CSAR' && grantType !== 'PNQ' && grantType !== 'PIU') {

                    if (grant.marketPriceAtAward <= 0 || grant.marketPriceAtAward >= 999999) {
                        alert.message = "Market Price must be greater than 0 and less than 999999.";
                    }
                }
                else if (grantType === 'PIU' && (grant.marketPriceAtAward < 0 || grant.marketPriceAtAward >= 999999)) {
                    alert.message = "Market Price at Grant must be greater than or equal to 0 and less than 999999.";
                }
                if (me.isHybridModel()) {
                    if (grant.performanceCycleSegmentsHybridCopy) grant.performanceCycleSegments = angular.copy(grant.performanceCycleSegmentsHybridCopy);
                    if (!grant.performanceCycleSegments || grant.performanceCycleSegments.length === 0) {
                        alert.message = "There must be at least one performance cycle.";
                    }
                    else {
                        let totalCycleShares = 0;
                        let totalCyclePercentShares = 0;
                        grant.performanceCycleSegments.forEach((cycle, idx, cycles) => {
                            totalCycleShares += cycle.cycleTargetShares;
                            totalCyclePercentShares += cycle.percentSharesGranted;
                            if (cycle.performanceMetricSegments) {
                                cycle.performanceMetricSegments.forEach(metric => {
                                    if (!metric.metricTargetShares || metric.metricTargetShares <= 0) {
                                        alert.message = "Metric shares must be more than 0.";
                                        return;
                                    }
                                });
                            }
                            else {
                                alert.message = "Performance cycle must be selected for each segment.";
                            }
                            if (!cycle.vestDate) {
                                alert.message = "Vest date must be selected for each segment.";
                            }
                            else if (!cycle.performanceScheduleId || cycle.performanceScheduleId <= 0) {
                                alert.message = "Performance cycle must be selected for each segment.";
                            }                            
                            else if (cycle.percentSharesGranted <= 0 || cycle.percentSharesGranted > 100) {
                                alert.message = "% of Granted Shares should be between 0 and 100.";
                            }
                            else if (idx === cycles.length - 1) {
                                if (Math.round(totalCyclePercentShares) !== 100) {
                                    alert.message = "Total % of Granted Shares must be 100%.";
                                }
                                else if (totalCycleShares !== grant.sharesGranted) {
                                    alert.message = "Total cycle shares must be equal granted shares.";
                                }
                            }
                        });
                    }

                }

                if (alert.message.length === 0 && grant.awardComment.length > 250) {

                    alert.message = "Grant Comment is limited to 250 characters.";
                }

                if (alert.message.length > 0) {
                    uiAlertsService.clearAlerts();
                    me.valService.validationContext.persistTabErrors = true;
                    alert.type = "danger";
                    uiAlertsService.addNewAlert(alert);
                    me.grantService.isInitialized.initialized = true;
                    return;

                } else {
                    // updating 
                    me.grantService.isInitialized.initialized = true;
                    if (grant.performanceAwardType && grant.performanceAwardType === 'Multiplier') {
                        grant.performanceScheduleId = grant.originialPerformanceScheduleId;
                    }


                    if (grant.originaVestingTemplateId > 0 && grant.vestingTemplateId !== grant.originaVestingTemplateId && !grant.isHybridModel ) {
                        var confirm = $confirm({
                            text:
                                'All the changes done on vesting schedule if any will be wiped off and default data from the vesting template will be copied over. Are you sure you want to change the vesting schedule?'
                        },
                            { size: 'sm' });
                        confirm.then(function () {
                            grant.vestingTemplateId = grant.originaVestingTemplateId;
                            updateAwards(shouldExitAfterwards, grant, grantType);
                        });

                    } else {
                        updateAwards(shouldExitAfterwards, grant, grantType);
                    }
                }

            }

        }

        me.isHybridModel = function () {
            return $localStorage.userProfileLocal.enabledHybridModel && me.grantService.grant.isHybridModel;
        }

        me.isCustomExpensingDateEnabled = function () {            
            return $localStorage.userProfileLocal.enableCustomExpensingDate && me.grantService.grant.useCustomExpensingDate;
        }

        function validateGrantAttributes(originalGrantAttributes : admin.grants.GrantAttribute[], modifiedGrantAttributes : admin.grants.GrantAttribute[]){
          return modifiedGrantAttributes.filter(grantAttribute => {
                if(grantAttribute.isDirty)
                {
                    const orgGrantAttribute = originalGrantAttributes.find(orgAttr => orgAttr.attributeId === grantAttribute.attributeId);
                    if(!orgGrantAttribute) return false;    
                    if (orgGrantAttribute.value === undefined &&  grantAttribute.value?.toString().trim() === "") {
                        return false;
                    }
                    else 
                    {
                        return orgGrantAttribute.value?.toString().trim() !== grantAttribute.value?.toString().trim();
                    }
                     
                }
           });
        }

        function updateAwards(shouldExitAfterwards, grant, grantType, saveflag?) {
            saveflag = saveflag !== undefined && saveflag;
            // check if ISO is compliance
            if (me.grantType === "ISO" && checkISOGrants(grant) && !saveflag) {
                // confirmation pop up
                var confirm = $confirm(
                    { text: 'Grant Price is less than Fair Market Value, which is in violation of IRS rule 422(b). Click OK to continue or Cancel to return without Saving.' },
                    { size: 'sm' }
                );
                confirm.then(function () {
                    updateAwards(shouldExitAfterwards, grant, grantType, true);
                });
                return;
            }
            // check piu plan settings
            if (grantType === 'PIU' && !me.grantService.enablePiu) {
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert({
                    "type": "danger",
                    "message": "The selected plan prohibits PIUs. In order to select PIU as the grant type, select a plan that allows PIUs."
                });
                me.grantService.isInitialized.initialized = true;
                return;
            }
            else if (grantType === 'PIU' && !me.grantService.piuPlanDistributionMethod) {
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert({
                    "type": "danger",
                    "message": "PIU Settings must be completed for the selected Stock Incentive Plan (Plan Settings) before a PIU grant can be issued from the plan"
                });
                me.grantService.isInitialized.initialized = true;
                return;
            }

            // updating 
            uiAlertsService.clearAndSaving();
            me.grantService.isInitialized.initialized = false;
            var updatePromise = me.grantService.updateMethodCaller(grant.id, grant);
            updatePromise.then(function (result) {
                uiAlertsService.clearAlerts();
                if (result.successful) { $scope.getAwardType({ AwardType: grantType }); }
                uiAlertsService.alerts.push({
                    type: result.successful ? (!result.successfulWithWarnings ? "success" : "warning") : "warning",
                    message: result.successful ? (!result.successfulWithWarnings ? 'Grant updated successfully.' : result.warnings[0]) : 'Unable to update grant'
                });

            });
            updatePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
                me.grantService.isInitialized.initialized = true;
                shouldExitAfterwards = false;
            });
            updatePromise.finally(function () {
                if (shouldExitAfterwards)
                    window.location.href = '/em/Administration/Grants/Index';
            });
        };

        function checkISOGrants(grant) {
            return grant.grantPrice < grant.marketPriceAtAward;
        };

        function isAnyNonemployee() {
            return me.grantService.preselectedGrantees.rows.some(function (grantee) {
                return grantee.equityHolderCompanyInfo.relationship === 'Non-Employee';
            });
        }

        function isGrantDateAfterAnyTerminationDate() { //TODO: need more clarification on this 
            var grantDateTime = me.grantService.grant.grantDate.getTime();
            return me.grantService.preselectedGrantees.rows.some(function (grantee) {
                return grantee.equityHolderCompanyInfo.terminationDate &&
                    (grantee.equityHolderCompanyInfo.terminationDate.getTime() < grantDateTime);
            });
        }

        function isNumeric(n) {
            return !isNaN(parseFloat(n)) && isFinite(n);
        }

        $scope.$on('finishUpdatingInGrantsIndependentTab', function () {
            $scope.getAwardType({ AwardType: me.grantService.grant.awardType });
        });

        $scope.$on("expandPerformanceBody",
            function () {
                me.useExpandedSize = !me.useExpandedSize;

                $timeout(function () {
                    window.dispatchEvent(new Event('resize'));
                }, 100);
            });

        $scope.$watch(function () {
            return me.currentState.current.name;
        },
            function () {
                if (me.currentState.current.name) {
                    me.disabledBtnClass = me.currentState.current.name === 'VestingSchedules' || me.currentState.current.name === 'Cancellations.NewCancellation' ? 'disabled-btn' : '';
                }
            });

        $scope.$watch(() => me.currentState.current.name, (newState) => {
            me.containerClass = getContainerClass(newState);
        });

        // Hack to force ui-grid instances to resize after full-width class change
        $scope.$watch(() => me.containerClass, () => {
            $timeout(() => $(".ui-grid").parent().trigger("resize"), 100);
        });

        function getContainerClass(stateName: string) {
            switch (stateName) {
                case "PerformanceEarning":
                case "Transactions":
                case "Cancellations":
                    return me.useExpandedSize ? "container full-width" : "container";
                case "Documents":
                    return "";
                default:
                    return "container";
            }
        }
    }

})();
