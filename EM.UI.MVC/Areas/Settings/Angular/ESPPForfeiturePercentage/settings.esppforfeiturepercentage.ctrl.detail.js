(function () {
    angular.module("settings.esppforfeiturepercentage").controller("settingsEsppForfeiturePercentageDetailController", ctrlFn);
    ctrlFn.$inject = ["settingsEsppForfeiturePercentageService", "$confirm", "uiAlertsService", "$scope", "$q", "profileState", "validationService", "deleteService", "$localStorage", "$state", "uiGridConstants" ];

    function ctrlFn(settingsEsppForfeiturePercentageService, $confirm, uiAlertsService, $scope, $q, profileState, validationService, deleteService, $localStorage, $state, uiGridConstants) {
        var me = this;
        me.valSvc = validationService;
        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        settingsEsppForfeiturePercentageService.isInitialized.initialized = false;
        me.settingsEsppForfeiturePercentageService = settingsEsppForfeiturePercentageService;
        me.isOnFocus = true;
        uiAlertsService.alerts = [];
        me.forfeiturepercentage = {};
        me.forfeitureOptions = [];
        //setting timeout so this context gets set when on this page,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        setTimeout(function () { currentContext.set("SETTINGS.ESPPFORFEITUREPERCENTAGE.ESPPFORFEITUREPERCENTAGEDETAIL")}, 10);

        // Data load

        me.loadforfeitureoptions = function() {
            var promise = me.settingsEsppForfeiturePercentageService.getForfeitureOptions();
            promise.then(function (data) {
                me.forfeitureOptions = settingsEsppForfeiturePercentageService.massageOptionsData(data);
                data.ppMonths.unshift({ id: "0", value: "ALL" });
                data.experienceGroups.unshift({ id: "0", value: "ALL" });
                console.log(data);
                me.ppMonths = data.ppMonths;
                me.experienceGroups = data.experienceGroups;
            });
            return promise;
        }

      
        var loadData = function (id) {
            var promises = {};
            promises.feiturePercentage = me.settingsEsppForfeiturePercentageService.getEsppForfeiturePercentage(id);
            promises.options = me.loadforfeitureoptions();
            $q.all(promises).then(function (results) {
                me.forfeiturepercentage = results.feiturePercentage;
                me.forfeiturepercentage.asofdate = new Date(me.forfeiturepercentage.asofdate);
            }).finally(function () {
                me.settingsEsppForfeiturePercentageService.isInitialized.initialized = true;
            });

        }
        function loadDefaults() {
            me.forfeiturepercentage.forfeitureExpPctId = 0;
            me.forfeiturepercentage.experienceGroupId = 0;
            me.forfeiturepercentage.ppmonths = 0;
            var promise = me.loadforfeitureoptions();
            promise.finally(function () {
                me.settingsEsppForfeiturePercentageService.isInitialized.initialized = true;
            });
        };

        me.isNewForfeiture = true;
        me.shouldExitAfterOperation = false;

        if (hasNoId()) {
            me.forfeitureExpPctId = 0;
            loadDefaults();
            me.isNewForfeiture = true;
        } else {
            var pathArray = window.location.pathname.split('/');
            me.forfeitureExpPctId = pathArray.pop();
            me.isNewForfeiture = false;
            loadData(me.forfeitureExpPctId);
        }

        function hasNoId() {
            var currentPathArray = window.location.pathname.split('/');
            var pathId = currentPathArray.pop();
            if (isNaN(pathId)) {
                return true;
            } else if (pathId > 0) {
                return false;
            }
            return true;
        }
        me.closeAlert = function (index) {
            uiAlertsService.closeAlert(index);
        };
        me.changeDateFormat = function (date1) {
            var mm = date1.getMonth() + 1; // getMonth() is zero-based
            var dd = date1.getDate();
            return [(mm > 9 ? '' : '0') + mm, (dd > 9 ? '' : '0') + dd + date1.getFullYear()].join('');
        };

        me.persistForfeiture = function (shouldExit, event) {
            uiAlertsService.clearAlerts();
            // check validation
            var activeForm = $scope.forfeiturePercentageForm;
            var isInValid = activeForm.$invalid;
            me.settingsEsppForfeiturePercentageService.isInitialized.initialized = false;
            var alert = {};
            if (isInValid) {
                alert.type = "danger";
                alert.message = "There are missing fields required for save or erroneous entry. See fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                validationService.setFormDirty(activeForm);
                me.settingsEsppForfeiturePercentageService.isInitialized.initialized = true;
            } else {
                me.shouldExitAfterOperation = shouldExit;
                alert.type = "info";
                alert.message = "Saving...";
                uiAlertsService.addNewAlert(alert);

                if (me.isNewForfeiture) {
                    me.createForfeiturePercentage();
                } else {
                    me.updateForfeiturePercentage();
                }
            }
        }
        //create
        me.createForfeiturePercentage = function () {
            me.settingsEsppForfeiturePercentageService = true;
            settingsEsppForfeiturePercentageService.isInitialized.initialized = false;
            var forfeiturepercent = {
                experienceGroupId: me.forfeiturepercentage.experienceGroupId,
                asofdate: me.forfeiturepercentage.asofdate,
                ppmonths: me.forfeiturepercentage.ppmonths,
                forfeiturePct: me.forfeiturepercentage.forfeiturePct,
                companyId: me.forfeiturepercentage.companyId,
                strCombine : "0"
            }
            var createPromise = settingsEsppForfeiturePercentageService.createEsppForfeiturePercentage(forfeiturepercent);
            createPromise.then(function (resp) {
                var alert = {};

                alert.message = "Forfeiture Percentage created successfully";
                me.isNewVolatilityRate = false;

                alert.type = "success";
                uiAlertsService.addNewAlert(alert);
                console.log($state);
                if (me.shouldExitAfterOperation) {
                    me.exit();
                }
                else {
                    window.location.href = '/em/Settings/EsppForfeiturePercentage/Detail/' + resp.createdIds[0];
                }
            });
            createPromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
                me.settingsEsppForfeiturePercentageService.isInitialized.initialized = true;
            });

            createPromise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };
                me.settingsEsppForfeiturePercentageService.isInitialized.initialized = true;
            });
           
        }

        // Update
        me.updateForfeiturePercentage = function () {
            me.settingsEsppForfeiturePercentageService.isInitialized.initialized = false;
            var forfeiturepercent = {
                id: me.forfeiturepercentage.id,
                forfeitureExpPctId: me.forfeiturepercentage.forfeitureExpPctId,
                experienceGroupId: me.forfeiturepercentage.experienceGroupId,
                asofdate: me.forfeiturepercentage.asofdate,
                ppmonths: me.forfeiturepercentage.ppmonths,
                forfeiturePct: me.forfeiturepercentage.forfeiturePct,
                companyId: me.forfeiturepercentage.companyId,
                strCombine: me.forfeiturepercentage.strCombine
            }
            var savePromise = settingsEsppForfeiturePercentageService.updateEsppForfeiturePercentage(forfeiturepercent);
            savePromise.then(function (resp) {
                var alert = {};
                alert.type = "success";
                alert.message = "Update successful";
                me.forfeiturepercentage.strCombine = me.forfeiturepercentage.companyId + me.changeDateFormat(me.forfeiturepercentage.asofdate) + me.forfeiturepercentage.experienceGroupId + me.forfeiturepercentage.ppmonths;
                uiAlertsService.addNewAlert(alert);
                if (me.shouldExitAfterOperation) {
                    me.exit();
                }
            });
            savePromise.catch(function (err) {
                uiAlertsService.createErrorAlert(err);
                me.settingsEsppForfeiturePercentageService.isInitialized.initialized = true;
            });
            savePromise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };
                me.settingsEsppForfeiturePercentageService.isInitialized.initialized = true;
            });
        }

        me.saveForfeiture = function () {
            me.persistForfeiture(false);
        }

        me.saveForfeitureAndExit = function () {
            me.persistForfeiture(true);
        }

        me.exit = function () {
            if (hasNoId()) {
                window.location.href = './Index';
            } else {
                window.location.href = '../Index';
            }

        }

        me.actionList = [
            {
                displayName: "Save",
                action: me.saveForfeiture,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: me.saveForfeitureAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: me.exit
            }
        ];

    }
})();