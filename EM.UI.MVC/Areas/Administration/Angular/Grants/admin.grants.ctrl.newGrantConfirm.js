(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsNewGrantConfirmController', ctrlFn);

    ctrlFn.$inject = ["$scope", "grantService", "uiAlertsService", "$state", "$stateParams", '$confirm'];
    function ctrlFn($scope, grantService, uiAlertsService, $state, $stateParams, $confirm) {
        uiAlertsService.clearAlerts();
        if (!$stateParams.grantType) {
            $state.go("Grantees");
        }
        var vm = this;

        // set values
        vm.$state = $state;
        vm.grantService = grantService;
        vm.grantService.selectedPlan = $stateParams.selectedPlan;
        vm.grantService.selectedTemplate = $stateParams.selectedTemplate;
        vm.grantService.grantType = $stateParams.grantType;
        vm.grantService.newGrants = $stateParams.newGrants;
        vm.grantService.awardLabels = $stateParams.awardLabels;
        vm.grantService.planId = $stateParams.planId;

        vm.grantService.isValidNewGrants = false;
        vm.grantService.securityName = "";
        vm.awardLabels = "";
        vm.isLoading = false;

        createLabelsString();

        getSecurityName();

        vm.grantService.validateAndCreate = function (isValidateOnly, isCancelReplace, alsoValidateIRC422) {

            var alert = {};
            vm.isLoading = true;

            var newGrants = [];
            vm.grantService.newGrants.forEach(function (newGrant) {
                if (newGrant.isSelectedToCreate) {
                    newGrants.push(newGrant);
                }
            });


            //validation
            var activeForm = $scope.confirmBodyForm.grantConfirmDetailForm;

            if (activeForm.$invalid) {
                alert.type = "danger";
                alert.message = "There are missing fields or fields that should be entered in a correct format before taking an action.";
                uiAlertsService.addNewAlert(alert);
                return;
            }

            if (vm.grantService.grantType === "PIU" && !isValidateOnly && newGrants.some(function (newGrant) {
                return newGrant.marketPriceAtAward === 0;
            })) {
                $confirm({ text: "If the market price = 0 at grant, then the expense reports could be incorrect. A Fair Value Override setting should be used.", title: "Warning" }, { size: "sm" }).then(function () {
                    processValidateOrCreate(isValidateOnly, alsoValidateIRC422, newGrants);
                }).catch(function () {
                    vm.isLoading = false;
                });
            }
            else {
                processValidateOrCreate(isValidateOnly, alsoValidateIRC422, newGrants);
            }
        }

        function processValidateOrCreate(isValidateOnly, alsoValidateIRC422, newGrants) {
            var promise;
            var alert = {};

            uiAlertsService.clearAlerts();
            if (isValidateOnly) {
                alert.type = 'info';
                alert.message = 'Validating new grant(s)...';
                uiAlertsService.addNewAlert(alert);
                promise = createMethodCaller(vm.grantService.grantType, newGrants, true, false, alsoValidateIRC422);

            } else {

                uiAlertsService.createSavingAlert();
                promise = createMethodCaller(vm.grantService.grantType, newGrants, false, false, alsoValidateIRC422);
            }

            promise.then(function (result) {

                uiAlertsService.clearAlerts();

                if (isValidateOnly) {
                    vm.grantService.isValidNewGrants = true;
                }

                else {
                    var selectedGranteesNum = newGrants.length;

                    alert.type = 'success';
                    alert.message = selectedGranteesNum + ' grant(s) have been created in Pending Status. ';

                    uiAlertsService.addNewAlert(alert);

                    // totango tracking
                    if (useTotango) {
                        totango.track("Add Grant", totangoModules.grant);
                    }

                    window.location.href = './Index';
                }


            });
            promise.catch(function (err) {

                vm.grantService.isValidNewGrants = false;
                var errResponse = err.data.errors;
                var granteeIds = err.data.createdIds;
                uiAlertsService.clearAlerts();

                if (isValidateOnly) {

                    alert.type = 'warning';
                    alert.message = "No grants can be created due to warnings/errors. Please make the correct changes; if making edits on this page, please press validate to enable the 'Create' button.";
                } else {
                    alert.type = 'danger';
                    alert.message =
                        "No grants can be created due to errors. Please correct all errors; if making edits on this page, please press validate to enable the 'Create' button.";
                }
                uiAlertsService.addNewAlert(alert);

                var lookupTable = {};
                for (var i = 0, j = granteeIds.length; i < j; i++) {
                    lookupTable[granteeIds[i]] = errResponse[i];
                }

                vm.grantService.newGrants.forEach(function (newGrant) {
                    if (newGrant.isSelectedToCreate) {
                        var message = lookupTable[newGrant.equityHolder.id];
                        if (message) {
                            newGrant.validationMessage = message;
                        }
                    }
                });

            });
            promise.finally(function () {
                vm.isLoading = false;

            });
        }



        function createMethodCaller(grantType, newGrants, isValidateOnly, isCancelReplace, alsoValidateIRC422) {

            if (grantType === "ISO") return grantService.createISO(newGrants, isValidateOnly, isCancelReplace, alsoValidateIRC422);
            if (grantType === 'NQSO') return grantService.createNQSO(newGrants, isValidateOnly);
            if (grantType === 'SSAR') return grantService.createSSAR(newGrants, isValidateOnly);
            if (grantType === 'CSAR') return grantService.createCSAR(newGrants, isValidateOnly);
            if (grantType === 'RSU') return grantService.createRSU(newGrants, isValidateOnly);
            if (grantType === 'RSA') return grantService.createRSA(newGrants, isValidateOnly);
            if (grantType === 'RSP') return grantService.createRSP(newGrants, isValidateOnly);
            if (grantType === 'CRSU') return grantService.createCRSU(newGrants, isValidateOnly);

            if (grantType === 'CPSU') {
                if (grantService.grant.performanceAwardType === "Multiplier") {
                    return grantService.createCPSUM(newGrants, isValidateOnly);
                } else if (grantService.grant.performanceAwardType === "Banking") {

                    return grantService.createCPSUB(newGrants, isValidateOnly);
                }
            }

            if (grantType === 'PSS') {
                if (grantService.grant.performanceAwardType === "Multiplier") {
                    return grantService.createPSSM(newGrants, isValidateOnly);
                } else if (grantService.grant.performanceAwardType === "Banking") {
                    return grantService.createPSSB(newGrants, isValidateOnly);
                }
            }

            if (grantType === 'PSU') {
                if (grantService.grant.performanceAwardType === "Multiplier") {
                    return grantService.createPSUM(newGrants, isValidateOnly);
                } else if (grantService.grant.performanceAwardType === "Banking") {
                    return grantService.createPSUB(newGrants, isValidateOnly);
                }
            }

            if (grantType === 'PNQ') {
                newGrants.forEach(function (newGrant) {
                    newGrant.performanceAwardType = "Banking";
                });

                return grantService.createPNQ(newGrants, isValidateOnly);
            }

            if (grantType === 'PIU') {
                if (grantService.grant.piuVestingType === "Time Based") {
                    return grantService.createPIU(newGrants, isValidateOnly);
                } else if (grantService.grant.piuVestingType === "Performance Based") {
                    return grantService.createPPIU(newGrants, isValidateOnly);
                }
            }

            return "";
        };


        function getSecurityName() {
            vm.isLoading = true;
            var getPlanPromise = grantService.getPlan(vm.grantService.planId);
            getPlanPromise.then(function (result) {
                vm.grantService.securityName = result.security.displaySecurityName;
            });
            getPlanPromise.catch(function (err) {

            });
            getPlanPromise.finally(function () {
                // 1st param: isValidateOnly
                // 2nd param: isCancelReplace
                // 3rd param: alsoValidateIRC422, special case for new ISO
                vm.grantService.validateAndCreate(true, false, true);
            });
        }

        function createLabelsString() {
            var labelString = "";
            for (var i = 0, j = vm.grantService.grant.awardLabels.length; i < j; i++) {
                if (i !== (j - 1)) {
                    labelString += vm.grantService.grant.awardLabels[i] + ", ";
                } else {
                    labelString += vm.grantService.grant.awardLabels[i];
                }
            }
            vm.awardLabels = labelString;

        }

    }


})();