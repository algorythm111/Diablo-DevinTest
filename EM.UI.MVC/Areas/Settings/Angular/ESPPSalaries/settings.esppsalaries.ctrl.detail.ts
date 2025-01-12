(function () {
    angular.module("settings.esppSalaries").controller("settingsEsppSalaryDetailController", ctrlFn);
    ctrlFn.$inject = ["settingsEsppSalariesService", "$scope", "validationService", "uiAlertsService", "$state", "$sessionStorage", "$q", "$timeout", "$localStorage"];

    function ctrlFn(settingsEsppSalariesService, $scope, validationService, uiAlertsService, $state, $sessionStorage, $q, $timeout, $localStorage) {
        var me = this;
        let companyCurrencySettings = $localStorage.userProfileLocal.companyCurrencySettings;
        if (companyCurrencySettings) {
            me.currencies = companyCurrencySettings.currencies;
            me.allowMulticurrency = companyCurrencySettings.allowMultiCurrency;
            me.baselineCurrency = companyCurrencySettings.companyCurrency;
        }

        me.finished = false;
        me.valSvc = validationService;
        me.settingsEsppSalariesService = settingsEsppSalariesService;
        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        //setting timeout so this context gets set when on this page,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        setTimeout(function () { currentContext.set("SETTINGS.ESPPSALARIES.ESPPSALARIESDETAIL") }, 10);
        me.isOnFocus = true;
        me.salary = {};
        me.equityholders = {};
        me.settingsEsppSalariesService.isInitialized.initialized = false;

        if ($localStorage.userProfileLocal.hideEqhCode === 'Y' &&
            ($localStorage.userProfileLocal.roleId === 23)) {
            me.showIcon = true;
            me.eqhCodeVisible = false;
        } else {
            me.showIcon = false;
            me.eqhCodeVisible = true;
        }

        $scope.eqhTypeAheadLabel = function (eq) {
            var label = "";
            var firstName = eq.firstName ? eq.firstName : ''; // first, last and owner name could be undefined, so convert it to ""
            var lastName = eq.lastName ? eq.lastName : '';
            var ownerName = eq.ownerName ? eq.ownerName : '';            
            var equityHolderCode = eq.equityHolderCode ? eq.equityHolderCode : "";
            if (!me.showIcon) {
                label = firstName + ' ' + lastName + ' (' + equityHolderCode + ') ' + ownerName;
            } else {
                label = ownerName.split("(")[0];
            }
            return label;
        }

        me.loadequityholders = function (id) {
            var promise = settingsEsppSalariesService.getparticipants(id);
            promise.then(function (data) {
                me.equityholders = data.data;
            }).finally(function () {
                me.settingsEsppSalariesService.isInitialized.initialized = true;
                me.finished = true;
            });
            return promise;
        }

        me.salaryDetail = function (id) {
            var promise = settingsEsppSalariesService.getEsppSalary(id);
            promise.then(function (result) {
                me.salary.payrollDataId = result.data.payrollDataId;
                me.salary.equityholder = result.data.equityHolder;
                me.salary.equityholderId = result.data.equityholderId;
                me.salary.annualSalary = result.data.annualSalary;
                me.salary.payPeriodFrequency = result.data.payPeriodFrequency;
                me.salary.asOfDate = new Date(result.data.asOfDate);
                me.salary.hdnEquityholderId = me.salary.equityholderId;
                me.salary.hdnAsOfDate = me.salary.asOfDate;
                me.ownerName = result.data.name; //$item.firstName + " " + $item.lastName + "(" + $item.equityHolderCode + ")";
                me.salary.annualSalaryCurrency = result.data.annualSalaryCurrency;

            });
            return promise;
        };

        var loadData = function (id) {
            var promise1 = me.salaryDetail(id);
            promise1.then(function (result) {
                var promise2 = me.loadequityholders(me.salary.equityholderId);
                me.finished = true;
            }).catch(function(error){
                if(error.status === 401)                
                me.exit();
            });

        }

        function loadDefaults() {
            me.salary.payrollDataId = 0;
            me.loadequityholders(0);
        };

        me.isNewSalary = true;
        me.shouldExitAfterOperation = false;

        if (hasNoId()) {
            me.payrollDataId = 0;
            loadDefaults();
            me.isNewSalary = true;
        } else {
            var pathArray = window.location.pathname.split('/');
            me.payrollDataId = pathArray.pop();
            me.isNewSalary = false;
            loadData(me.payrollDataId);
        }


        me.changeAnnualCurrency = function (isocode) {
            me.salary.annualSalaryCurrency = isocode;
        }
        function hasNoId() {
            var currentPathArray = window.location.pathname.split('/');
            var pathId = currentPathArray.pop();
            if (isNaN(+pathId)) {
                return true;
            } else if (+pathId > 0) {
                return false;
            }
            return true;
        }
        me.closeAlert = function (index) {
            uiAlertsService.closeAlert(index);
        };

        me.persistSalary = function (shouldExit, event) {
            uiAlertsService.clearAlerts();
            // check validation
            var activeForm = $scope.SalaryDetailForm;
            var isInValid = activeForm.$invalid;
            me.settingsEsppSalariesService.isInitialized.initialized = false;
            const alert = {} as IAlert;
            if (isInValid) {
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                validationService.setFormDirty(activeForm);
                me.settingsEsppSalariesService.isInitialized.initialized = true;
            } else {
                me.shouldExitAfterOperation = shouldExit;
                alert.type = "info";
                alert.message = "Saving...";
                uiAlertsService.addNewAlert(alert);

                if (me.isNewSalary) {
                    me.createEsppSalary();
                } else {
                    me.updateEsppSalary();
                }
            }
        }
        me.createEsppSalary = function () {
            me.settingsEsppSalariesService.isInitialized.initialized = false;

            var vr = {};
            vr = me.salary;
            var promise = settingsEsppSalariesService.createEsppSalary(vr);

            promise.then(function result(resp) {
                const alert = {} as IAlert;

                alert.message = "Salary created successfully";
                me.isNewVolatilityRate = false;

                alert.type = "success";
                uiAlertsService.addNewAlert(alert);
                console.log($state);
                if (me.shouldExitAfterOperation) {
                    me.exit();
                }
                else {
                    window.location.href = '/em/Settings/EsppSalaries/Detail/' + resp.createdIds[0];
                }
            });
            promise.catch(function (err) {
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };
                me.settingsEsppSalariesService.isInitialized.initialized = true;
            });
        }
        me.updateEsppSalary = function () {
            me.settingsEsppSalariesService.isInitialized.initialized = false;
            let vr = { ...me.salary };

            var promise = settingsEsppSalariesService.updateEsppSalary(vr, vr.payrollDataId);
            promise.then(function result(resp) {
                const alert = {} as IAlert;
                alert.type = "success";
                alert.message = "Update successful";
                uiAlertsService.addNewAlert(alert);
                me.salary.hdnEquityholderId = me.salary.equityholderId;
                me.salary.hdnAsOfDate = me.salary.asOfDate;
                if (me.shouldExitAfterOperation) {
                    me.exit();
                }
            });
            promise.catch(function (err) {
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };
                me.settingsEsppSalariesService.isInitialized.initialized = true;

            });
        }

        me.participantTypeAheadFormat = function (model) {
            if (me.participant && me.participant.constructor === Array) {
                for (var i = 0; i < me.proxyparticipant.length; i++) {
                    var cur = me.participant[i];
                    if (model === cur.ownerName) {
                        return cur.ownerName;
                    }
                }
            }
            return model;
        };


        me.pickparticipant = function ($item) {
            me.participant = $item;

            var firstName = $item.firstName ? $item.firstName : ""; // first, last and owner name could be undefined, so convert it to ""
            var lastName = $item.lastName ? $item.lastName : "";
            var ownerName = $item.ownerName ? $item.ownerName : "";
            var equityHolderCode = $item.equityHolderCode ? $item.equityHolderCode : "";
            
            if (!me.eqhCodeVisible) {
                me.participantSearchName = ownerName.split("(")[0];
                me.lastSearchedName = me.participantSearchName;
            } else {
                me.participantSearchName = lastName;
                if (firstName) {
                    me.participantSearchName += ", " + firstName + " ";
                }
                me.participantSearchName += "(" + equityHolderCode + ") " + ownerName;
                me.lastSearchedName = me.participantSearchName;
            }

            me.salary.equityholderId = $item.id;
            me.salary.hdnEquityholderId = me.salary.equityholderId;

            if (me.allowMulticurrency) {
                if ($item.compensationSourceCurrency != "" && me.currencies.map(function (item) { return item.isoSymbol }).indexOf($item.compensationSourceCurrency) != -1) {
                    me.changeAnnualCurrency($item.compensationSourceCurrency);
                } else {
                    me.changeAnnualCurrency(me.baselineCurrency);
                }
            }
        };


        me.resetToSuccessfulSearch = function () {
            me.participantSearchName = me.lastSearchedName;
            me.isOnFocus = false;
            $timeout(function () {
                me.loadingparticipant = false;
                me.noparticipantFound = false;
            },
                500);
        }

        me.saveSalary = function () {
            me.persistSalary(false);
        }

        me.saveSalaryAndExit = function () {
            me.persistSalary(true);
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
                action: me.saveSalary,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: me.saveSalaryAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: me.exit
            }
        ];

    }

})();
