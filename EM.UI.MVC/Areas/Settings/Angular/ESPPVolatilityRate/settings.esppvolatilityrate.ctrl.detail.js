(function () {
    angular.module("settings.esppvolatilityrate").controller("settingsEsppVolatilityRateDetailController", ctrlFn);
    ctrlFn.$inject = ["settingsEsppVolatilityRateService", "$scope", "validationService","uiAlertsService", "$state", "$sessionStorage", "$q", "$timeout","$localStorage"];

    function ctrlFn(settingsEsppVolatilityRateService, $scope, validationService, uiAlertsService, $state, $sessionStorage, $q, $timeout, $localStorage) {
        var me = this;
        me.valSvc = validationService;
        me.settingsEsppVolatilityRateService = settingsEsppVolatilityRateService;
        settingsEsppVolatilityRateService.isInitialized.intialized = false;
        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        //setting timeout so this context gets set when on this page,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        setTimeout(function () { currentContext.set("SETTINGS.ESPPVOLATILITYRATE.ESPPVOLATILITYRATEDETAIL")}, 10);
        me.isOnFocus = true;
        me.storage = $sessionStorage;
        me.volatilityrate = {};
        me.esppSecurityList = { id: null, securityName: "ALL" };
        me.esppPlanList = [{ id: 0, planName: "ALL" }];
        me.esppOfferingPeriodList = [{ id: 0, offeringPeriodNumber: "ALL" }];
        me.esppPurchasePeriodList = [{ id: 0, purchasePeriodNum: "ALL" }];
        me.volatilityrate.securityId = null;
        me.volatilityrate.esppPlanId = 0;
        me.volatilityrate.offeringPeriodId = 0;
        me.volatilityrate.purchasePeriodId = 0;

        // data initialization
        me.loadSecurityList = function () {
            me.settingsEsppVolatilityRateService.isInitialized.initialized = false;
            var promise = settingsEsppVolatilityRateService.getEsppSecurityList();
            promise.then(function (data) {
                var sortedResults = _.sortBy(data, 'securityName');
                //me.esppSecurityList = sortedResults;
                console.log(sortedResults);
                var arr1 = me.massageOptionsData(sortedResults, "securityName2");
                arr1 = _.sortBy(arr1, 'securityName');
                if (data.length > 0)
                {
                    me.esppSecurityList = arr1;
                    me.volatilityrate.securityId = me.esppSecurityList[0].id;
                    me.loadPlanList(me.volatilityrate.securityId, true);
                } else {
                    arr1.unshift({ id: 0, securityName: "ALL" });
                    me.volatilityrate.securityId = 0;
                    me.esppPlanList = [{ id: 0, planName: "ALL" }];
                    me.esppOfferingPeriodList = [{ id: 0, offeringPeriodNumber: "ALL" }];
                    me.esppPurchasePeriodList = [{ id: 0, purchasePeriodNum: "ALL" }];
                }
                me.volatilityrate.esppPlanId = 0;
                me.volatilityrate.offeringPeriodId = 0;
                me.volatilityrate.purchasePeriodId = 0;
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true;
            });
            promise.finally(function() {
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true; 
            });
        }
        // data initialization
        me.loadPlanList = function (securityId,reset) {
            if (securityId != null ) {
            me.settingsEsppVolatilityRateService.isInitialized.initialized = false;
            var promise = settingsEsppVolatilityRateService.getEsppPlanList(securityId);
            promise.then(function (data) {
                var sortedResults = _.sortBy(data, 'planName');
                //me.esppPlanList = sortedResults;
                console.log(data);
                var arr2 = me.massageOptionsData(sortedResults, "planName2");
                arr2 = _.sortBy(arr2, 'planName');
                arr2.unshift({id: 0,planName: "ALL"});
                me.esppPlanList = arr2;
                me.volatilityrate.esppPlanId = 0;
                if (reset) {
                    me.esppOfferingPeriodList = [{ id: 0, offeringPeriodNumber: "ALL" }];
                    me.esppPurchasePeriodList = [{ id: 0, purchasePeriodNum: "ALL" }];
                    me.volatilityrate.offeringPeriodId = 0;
                    me.volatilityrate.purchasePeriodId = 0;
                } else {
                    if (me.volatilityrate.offeringPeriodId != 0) {
                        me.loadOfferingPeriodList(me.volatilityrate.esppPlanId,reset);
                    }
                }
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true;
            });
            promise.finally(function() {
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true; 
            });
            }
        }
        me.loadOfferingPeriodList = function (planId,reset) {
            if (planId != null) {
            me.settingsEsppVolatilityRateService.isInitialized.initialized = false;
            var promise = settingsEsppVolatilityRateService.getEsppOfferingPeriods(planId);
            promise.then(function (data) {
                data.forEach(function (item) {
                    item.offeringPeriodNumber = item.offeringPeriodNumber + " (" + item.beginDate + "-" + item.endDate + ")";
                });
                var sortedResults = _.sortBy(data, 'offeringPeriodNumber');
                //me.esppOfferingPeriodList = sortedResults;
                console.log(data);
                var arr3 = me.massageOptionsData(sortedResults, "offeringPeriodNumber2");
                arr3 = _.sortBy(arr3, 'offeringPeriodNumber');
                arr3.unshift({id: 0,offeringPeriodNumber: "ALL"});
                me.esppOfferingPeriodList = arr3;
                me.volatilityrate.offeringPeriodId = 0;
                if (reset) {
                    me.esppPurchasePeriodList = [{ id: 0, purchasePeriodNum: "ALL" }];
                    me.volatilityrate.purchasePeriodId = 0;
                } else {
                    if (me.volatilityrate.offeringPeriodId != 0) {
                        me.loadPurchasePeriodList(me.volatilityrate.offeringPeriodId,true);
                    }
                }
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true;
            });
            promise.finally(function() {
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true; 
            });
            }
        }

        me.loadPurchasePeriodList = function (opId,reset) {
            if(opId != null) {
            me.settingsEsppVolatilityRateService.isInitialized.initialized = false;
            var promise = settingsEsppVolatilityRateService.getEsppPurchasePeriods(opId);
            promise.then(function (data) {
                data.forEach(function (item) {
                    item.purchasePeriodNum = item.purchasePeriodNum + " (" + item.beginDate + "-" + item.endDate + ")";
                });
                var sortedResults = _.sortBy(data, 'purchasePeriodNum');
                //me.esppPurchasePeriodList = sortedResults;
                console.log(data);
                var arr4 = me.massageOptionsData(sortedResults, "purchasePeriodNum2");
                arr4 = _.sortBy(arr4, 'purchasePeriodNum');
                arr4.unshift({id: 0,purchasePeriodNum: "ALL"});
                me.esppPurchasePeriodList = arr4;
                me.volatilityrate.purchasePeriodId = 0;
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true;
            });
            promise.finally(function() {
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true; 
            });
            }
        }

        me.massageOptionsData = function(typeOfOption, str) {
            var optionValues = [];
            typeOfOption.forEach(function (option){
                var key = Object.keys(option)[0];
                var value = option[key];
                if (str==="securityName") {
                    optionValues.push({id: key,securityName: value});
                }
                else if (str==="securityName2") {
                    optionValues.push({id: option.id,securityName: option.securityName});
                }
                else if (str==="planName") {
                    optionValues.push({id: key,planName: value});
                }
                else if (str==="planName2") {
                    optionValues.push({id: option.id,planName: option.planName});
                }
                else if (str==="offeringPeriodNumber") {
                    optionValues.push({id: key,offeringPeriodNumber: value});
                }
                else if (str==="offeringPeriodNumber2") {
                    optionValues.push({id: option.id,offeringPeriodNumber: option.offeringPeriodNumber});
                }
                else if (str==="purchasePeriodNum") {
                    optionValues.push({id: key,purchasePeriodNum: value});
                }
                else if (str==="purchasePeriodNum2") {
                    optionValues.push({id: option.id,purchasePeriodNum: option.purchasePeriodNum});
                }
            });
            typeOfOption = optionValues;
            return typeOfOption;
        }

        var loadVolatilityRateDetail = function(id) {
            var promise = settingsEsppVolatilityRateService.getEsppVolatilityRateDetail(id);
            promise.then(function(result) {
                me.volatilityrate.volatilityRateId = result.volatilityRate.volatilityRateId;
                me.volatilityrate.volatilityDate = new Date(result.volatilityRate.volatilityDate);
                me.volatilityrate.volatilityRate = result.volatilityRate.volatilityRate;
                me.volatilityrate.securityId = result.volatilityRate.security.id;
                me.volatilityrate.esppPlanId = result.volatilityRate.esppPlan.id;
                me.volatilityrate.offeringPeriodId = result.volatilityRate.offeringPeriodId;
                me.volatilityrate.purchasePeriodId = result.volatilityRate.purchasePeriodId;
                me.volatilityrate.id = result.volatilityRate.id;
                me.volatilityrate.strCombine = result.volatilityRate.strCombine;
                var arr1 = me.massageOptionsData(result.securityList, "securityName");
                arr1 = _.sortBy(arr1, 'securityName');
                arr1.unshift({id: 0,securityName: "ALL"});
                me.esppSecurityList = arr1;
                var arr2 = me.massageOptionsData(result.planList, "planName");
                arr2 = _.sortBy(arr2, 'planName');
                arr2.unshift({id: 0,planName: "ALL"});
                me.esppPlanList = arr2;
                var arr3 = me.massageOptionsData(result.opList, "offeringPeriodNumber");
                arr3 = _.sortBy(arr3, 'offeringPeriodNumber');
                arr3.unshift({id: 0,offeringPeriodNumber: "ALL"});
                me.esppOfferingPeriodList = arr3;
                var arr4 = me.massageOptionsData(result.ppList, "purchasePeriodNum");
                arr4 = _.sortBy(arr4, 'purchasePeriodNum');
                arr4.unshift({id: 0,purchasePeriodNum: "ALL"});
                me.esppPurchasePeriodList = arr4;
                
            }).finally(function() {
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true;
            });
            return promise;
        };

        function loadDefaults(){
            me.volatilityrate.volatilityRateId = 0;
            me.loadSecurityList();
        };


        me.isNewVolatilityRate = true;
        me.shouldExitAfterOperation = false;

        if (hasNoId()) {
            me.volatilityRateId = 0;
            loadDefaults();
            me.isNewVolatilityRate = true;
        } else {
            var pathArray = window.location.pathname.split('/');
            me.volatilityRateId = pathArray.pop();
            me.isNewVolatilityRate = false;
            loadVolatilityRateDetail(me.volatilityRateId);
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

        me.persistVolatilityRate = function (shouldExit, event) {
            uiAlertsService.clearAlerts();
            // check validation
            var activeForm = $scope.volatilityDetailForm;
            var isInValid = activeForm.$invalid;
            me.settingsEsppVolatilityRateService.isInitialized.initialized = false;
            var alert = {};
            if (isInValid) {
                alert.type = "danger";
                alert.message = "There are missing fields required for save or erroneous entry. See fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                validationService.setFormDirty(activeForm);
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true;
            } else {
                me.shouldExitAfterOperation = shouldExit;
                alert.type = "info";
                alert.message = "Saving...";
                uiAlertsService.addNewAlert(alert);

                if (me.isNewVolatilityRate) {
                    me.createEsppVolatilityRate();
                } else {
                    me.updateEsppVolatilityRate();
                }
            }
        }
        me.createEsppVolatilityRate = function () {
            me.settingsEsppVolatilityRateService.isInitialized.initialized = false;

            var vr = {};
            vr = me.volatilityrate;
            vr.strCombine = "0";
            vr.id = 0;
            var promise = settingsEsppVolatilityRateService.createEsppVolatilityRate(vr);

            promise.then(function result(resp) {
                var alert = {};

                alert.message = "VolatilitiyRate created successfully";
                me.isNewVolatilityRate = false;

                alert.type = "success";
                uiAlertsService.addNewAlert(alert);
                console.log($state);
                if (me.shouldExitAfterOperation) {
                    me.exit();
                } 
                else {
                    window.location.href = '/em/Settings/EsppVolatilityRate/Detail/' + resp.createdVolatilityRateId;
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
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true;
            });
        }
        me.updateEsppVolatilityRate = function () {
            me.settingsEsppVolatilityRateService.isInitialized.initialized = false;
            var vr = {};
            vr = me.volatilityrate;

            var promise = settingsEsppVolatilityRateService.updateEsppVolatilityRate(vr, vr.volatilityRateId);
            promise.then(function result(resp) {
                var alert = {};
                alert.type = "success";
                alert.message = "Update successful";
                me.volatilityrate.strCombine = me.changeDateFormat(me.volatilityrate.volatilityDate) +me.volatilityrate.securityId + me.volatilityrate.esppPlanId + me.volatilityrate.offeringPeriodId + me.volatilityrate.purchasePeriodId;
                uiAlertsService.addNewAlert(alert);
                if (me.shouldExitAfterOperation) {
                    me.exit();
                }                
            });
            promise.catch(function (err) {
                uiAlertsService.createErrorAlert(err);
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true;
            });
            promise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };
                me.settingsEsppVolatilityRateService.isInitialized.initialized = true;

            });
        }

        me.saveVolatilityRate = function () {
            me.persistVolatilityRate(false);
        }

        me.saveVolatilityRateAndExit = function () {
            me.persistVolatilityRate(true);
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
                action: me.saveVolatilityRate,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: me.saveVolatilityRateAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: me.exit
            }
        ];

    }

})();
