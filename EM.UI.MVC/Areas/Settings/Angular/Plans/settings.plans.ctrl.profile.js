(function () {
    angular.module("settings.plans")
    .controller("settingsPlansProfileController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["planSvc", "$scope", "validationService"];
    function ctrlFn(planSvc, $scope, validationService) {
        var me = this;
        me.valSvc = validationService;
        me.planService = planSvc;
        me.planService.validationContext.activeForm = 'Profile';
        me.selectedAwardTypes = {};

        var pathArray = window.location.pathname.split('/');
        var planId = pathArray.pop();		

        if (planId === "Detail") {
            planSvc.loadDefaults();
        }
        else if (me.planService.planId !== planId) {
            planSvc.initializeData(planId);
        };

        // validation
        $scope.$watch('profileForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                me.planService.validationContext.profileForm = value;

                //Force the field validation
                if (me.planService.validationContext.persistTabErrors) {
                    me.valSvc.setFormDirty($scope.profileForm);
                }
            }
        });

        $scope.$on("manualValidation", function(event, data) {
            me.valSvc.setFormDirty($scope.profileForm);
        });

        // accordion controls
        me.profileSection = {}
        me.profileSection.open = true;
        me.reserveSharesSection = {}
        me.reserveSharesSection.open = true; 
        me.reserveShareParametersSection = {}
        me.reserveShareParametersSection.open = true;
        me.grantNamingSection = {}
        me.grantNamingSection.open = true;
        me.grantSettingsSection = {}
        me.grantSettingsSection.open = true;
        me.toggleAllText = "Collapse All";
        me.toggleAll = function () {
            if (me.toggleAllText === "Collapse All") {
                me.profileSection.open = me.reserveSharesSection
                    .open = me.reserveShareParametersSection
                    .open = me.grantNamingSection.open = me.grantSettingsSection.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.profileSection.open = me.reserveSharesSection
                    .open = me.reserveShareParametersSection
                    .open = me.grantNamingSection.open = me.grantSettingsSection.open = true;
                me.toggleAllText = "Collapse All";
            }
        }

        // placeholders for adding data
        me.rspAwardType = "";
        me.rspAsOfDate = new Date();
        me.rspReserveFactor = 1;
        me.rspRoundingChoice = "Down";
        me.rspApplyMaxPerf = false;
        me.rspReturnPerfCanc = false;

        me.setReserveSharesDefaults = function() {
            me.rshareAsOfDate = new Date();
            me.rshareComment = "";
            me.rshareShares = 0;
        }

        me.setReserveSharesDefaults();

        me.addReserveShare = function() {
            var reserveShare = {
                asOfDate: me.rshareAsOfDate,
                comment: me.rshareComment,
                shares:  me.rshareShares
            };

            var isDupe = me.rsAsOfDateDuplicate(reserveShare.asOfDate);

            if (!isDupe) {
                me.planService.planReserveShares.push(reserveShare);

                var curReserveShares = 0;
                var biggestDate = new Date(1900, 1, 1);
                var today = new Date();
                me.planService.planReserveShares.forEach(function(item) {
                    if (item.asOfDate > biggestDate && item.asOfDate <= today) {
                        curReserveShares = item.shares;
                        biggestDate = item.asOfDate;
                    }
                });
                me.planService.planDetail.currentReserveShares = curReserveShares;

                me.setReserveSharesDefaults();

                $scope.profileForm.reserveShareComment.$setPristine();
                $scope.profileForm.reserveShareShares.$setPristine();
                $scope.profileForm.rsAsOfDate.$setPristine();
            }
        }

        me.deleteReserveShare = function(index) {
            me.planService.planReserveShares.splice(index, 1);
        }

        me.addReserveShareParameter = function() {
            var rsp = {};
            rsp.awardType = me.rspAwardType;
            rsp.asOfDate = me.rspAsOfDate;
            rsp.reserveFactor = me.rspReserveFactor;
            rsp.roundingRule = me.rspRoundingChoice;
            rsp.applyMaximumPerformanceFactor = me.rspApplyMaxPerf;
            rsp.returnPerformanceCancellations = me.rspReturnPerfCanc;

            if (!me.isPerformanceAward(rsp.awardType)) {
                rsp.applyMaximumPerformanceFactor = false;
                rsp.returnPerformanceCancellations = false;
            }

            var isDupe = false;
            me.planService.planReserveShareParameters.forEach(function (item) {
                if (item.awardType === rsp.awardType && item.asOfDate === rsp.asOfDate) {
                    isDupe = true;
                }
            });

            if (!isDupe) {
                me.planService.planReserveShareParameters.push(rsp);
                me.rspApplyMaxPerf = false;
                me.rspReturnPerfCanc = false;
            }

        }

        me.isPerformanceAward = function(awardType) {
            if (awardType === "ISO") { return false; }
            if (awardType === "NQSO") { return false; }
            if (awardType === "CSAR") { return false; }
            if (awardType === "SSAR") { return false; }
            if (awardType === "RSA") { return false; }
            if (awardType === "RSP") { return false; }
            if (awardType === "RSU") { return false; }
            if (awardType === "CRSU") { return false; }
            if (awardType === "DIV") { return false; }
            return true;
        }

        me.isReserveShareCommentInvalid = function() {
            return !$scope.profileForm.reserveShareComment.$valid;
        }

        me.deleteReserveShareParameter = function(index) {
            me.planService.planReserveShareParameters.splice(index, 1);
        }

        me.shouldDisablePlanNamingPrefix = function() {
            if (planSvc.planDetail.planLevelGrantPrefix) {
                return false;
            }
            var exists = planSvc.planGrantNamingRules.some(function(rule) {
                if (rule.prefix) {
                    return true;
                }
                return false;
            });
            if (exists) {
                return true;
            }
            return false;
        }

        me.shouldDisablePlanNamingNumber = function () {

            if (planSvc.planDetail.planLevelNextGrantNumber) {
                return false;
            }
            var exists = planSvc.planGrantNamingRules.some(function (rule) {
                if (rule.nextNumber) {
                    return true;
                }
                return false;
            });
            if (exists) {
                return true;
            }
            
            return false;
        }

        me.shouldDisablePlanNamingSuffix = function () {
            if (planSvc.planDetail.planLevelGrantSuffix) {
                return false;
            }
            var exists = planSvc.planGrantNamingRules.some(function (rule) {
                if (rule.suffix) {
                    return true;
                }
                return false;
            });
            if (exists) {
                return true;
            }
        return false;
        }

        // don't allow multiple reserve share parameters for the same as of date
        me.rsAsOfDateDuplicate = function (asOfDate) {
            asOfDate.setHours(0, 0, 0, 0);
            var isDupe = false;
            me.planService.planReserveShares.forEach(function (item) {
                item.asOfDate.setHours(0, 0, 0, 0);
                if (item.asOfDate.valueOf() === asOfDate.valueOf()) {
                    isDupe = true;
                }
            });
            return isDupe;
        }
    }

})();