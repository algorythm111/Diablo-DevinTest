(function () {

    angular.module("settings.util")
    .controller("settingsVestingTemplateDetailsController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["$stateParams", "vestingTemplateSvc", "uiAlertsService", "$state", "$scope", "validationService", "$confirm", "$timeout"];
    function ctrlFn($stateParams, vestingTemplateSvc, uiAlertsService, $state, $scope, validationService, $confirm, $timeout) {

        var vm = this;

        vm.templateId = $stateParams.id;
        vm.templateSvc = vestingTemplateSvc;
        vm.valSvc = validationService;
        vm.totalShares = 100;

        uiAlertsService.clearAlerts();


        if (vm.templateId === "") vm.templateId = 0;


        var recalculateText = 'This option will save the template changes and then recalculate vesting and forfeiture amounts for ALL existing grants with this template. This action cannot be undone. Continue?';
        vm.saveAndRecalculate = function () {
            $confirm({ text: recalculateText }, { size: 'sm' })
                .then(function () {
                    vm.templateSvc.utilitiesMainService.isInitialized.intialized = false;
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavingAlert();
                    vm.persistTemplate(true);
                });
        };

        var doNotRecalculateText = 'This option will save the template changes without recalculating vesting and forfeiture amounts for ALL existing grants with this template. Continue?';
        vm.saveAndDontRecalculate = function () {
            $confirm({ text: doNotRecalculateText }, { size: 'sm' })
                .then(function () {
                    vm.templateSvc.utilitiesMainService.isInitialized.intialized = false;
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavingAlert();
                    vm.persistTemplate(false);
                });
        };

        vm.saveAndExit = function () {
            vm.templateSvc.utilitiesMainService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            vm.persistTemplate(false);
        };

        vm.persistTemplate = function (recalculate) {


            if (vm.totalShares !== 100) {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "Total percentage is not equal to 100";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
                vm.templateSvc.utilitiesMainService.isInitialized.intialized = true;
                return;
            }


            var segments = _.filter(vm.templateSvc.templateDetail.vestingTemplateSegments, function (item) { return item.vestingPercent === 0; });

            if (segments.length > 0) {
                var index = 0;
                var length = vm.templateSvc.templateDetail.vestingTemplateSegments.length;
                //var oldLength = length;
                while (index < length) {
                    if (vm.templateSvc.templateDetail.vestingTemplateSegments[index].vestingPercent === 0) {
                        vm.templateSvc.templateDetail.vestingTemplateSegments.splice(index, 1);
                        length -= 1;
                    } else {
                        index++;
                    }
                }

                var i = 0;
                vm.templateSvc.templateDetail.vestingTemplateSegments.forEach(function(item) {
                    i++;
                    item.segmentNumber = i;
                });

            }

            $timeout(function() {
                var isValid = vm.templateSvc.validationContext.isValid();
                if (isValid) {

                    var promise = vm.templateSvc.saveTemplate(vm.templateSvc.templateDetail, recalculate);

                    promise.then(function result() {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        // totango tracking
                        if (useTotango) {
                            totango.track("Update Vesting Schedule", totangoModules.setting);
                        }
                        $state.go("VestingTemplates", null, { reload: true });

                    });
                    promise.catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                    promise.finally(function () {
                        vm.templateSvc.utilitiesMainService.isInitialized.intialized = true;
                    });
                } else {
                    uiAlertsService.clearAlerts();
                    alert.type = "danger";
                    alert.message = "There are a few fields missing required for save. See the field(s) indicated below;";
                    uiAlertsService.addNewAlert(alert);
                    $scope.$broadcast("manualValidation", true);
                }
            });

            

            vm.templateSvc.utilitiesMainService.isInitialized.intialized = true;
        }

        vm.exit = function () {
            uiAlertsService.clearAlerts();
            $state.go("VestingTemplates", null, { reload: true });
        };

        vm.onSharesChange = function (index) {
            if (index && !vm.templateSvc.templateDetail.vestingTemplateSegments[index].vestingPercent) {
                vm.templateSvc.templateDetail.vestingTemplateSegments[index].vestingPercent = 0;
            };

            vm.totalShares = vm.templateSvc.templateDetail.vestingTemplateSegments.reduce(function (a, b) {
                var sum = a + b.vestingPercent;
                return sum;
            },
                0);
            if (vm.totalShares !== 100) {
                vm.valSvc.setFieldDirty($scope.vestingTemplateDetailForm.totalpercentage);
            }
        };

        vm.onSharesChange();

        vm.addNewSegments = function (index) {
            var segment = {};
            
            segment.segmentNumber = vm.templateSvc.templateDetail.vestingTemplateSegments.length + 1;
            segment.vestFrequency = '';
            segment.periodicUnits = 1;
            segment.periodicUnitType = '';
            segment.vestingPercent = 0;

            vm.templateSvc.templateDetail.vestingTemplateSegments.push(segment);

            $timeout(function() {
                $scope.$broadcast("focusTextInput-" + index);
            });
        };

        vm.deleteSegment = function (index) {
            if (vm.templateSvc.templateDetail.vestingTemplateSegments.length > 0) {
                vm.templateSvc.templateDetail.vestingTemplateSegments.splice(index, 1);

                for (var i = index; i < vm.templateSvc.templateDetail.vestingTemplateSegments.length; i++) {
                    vm.templateSvc.templateDetail.vestingTemplateSegments[i].segmentNumber = i + 1;
                }
            }

            vm.onSharesChange();
        }

        vm.formatDecimal = function (index) {
            if (vm.templateSvc.templateDetail.vestingTemplateSegments[index].periodicUnitType.toLowerCase() === "months" &&
                vm.templateSvc.templateDetail.vestingTemplateSegments[index].vestFrequency.toLowerCase() === "once at end") {
                if (angular.isNumber(vm.templateSvc.templateDetail.vestingTemplateSegments[index].periodicUnits)) {
                    vm.templateSvc.templateDetail.vestingTemplateSegments[index].periodicUnits =
                        vm.templateSvc.templateDetail.vestingTemplateSegments[index].periodicUnits.toFixed(2);
                }
            } else {
                if (angular.isNumber(vm.templateSvc.templateDetail.vestingTemplateSegments[index].periodicUnits)) {
                    vm.templateSvc.templateDetail.vestingTemplateSegments[index].periodicUnits =
                        vm.templateSvc.templateDetail.vestingTemplateSegments[index].periodicUnits.toFixed(0);
                }
            }
        }

        vm.actionList = [
            {
                displayName: "Save & Recalculate",
                action: vm.saveAndRecalculate,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Don't Recalculate",
                action: vm.saveAndDontRecalculate,
                safeForReadOnly: false
            }, ,
            {
                displayName: "Save & Exit",
                action: vm.saveAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: vm.exit
            }
        ];

        vm.templateSvc.initializeData(vm.templateId);

        //add watch for validation
        $scope.$watch('vestingTemplateDetailForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.templateSvc.validationContext.vestingTemplateDetailForm = value;
            }
        });

        //broadcast
        $scope.$on("manualValidation", function () {
            vm.valSvc.setFormDirty($scope.vestingTemplateDetailForm);
        });

        $scope.$watch(function() {
                return vm.templateSvc.isNewTemplate;
            },
            function() {
                if (vm.templateSvc.isNewTemplate) {
                    vm.actionList.forEach(function(item) {
                        if (item.displayName.toUpperCase() === "SAVE & EXIT" ||
                            item.displayName.toUpperCase() === "EXIT WITHOUT SAVING") {
                            item.disabled = false;
                        } else {
                            item.disabled = true;
                        }
                    });
                } else {
                    vm.actionList.forEach(function(item) {
                        if (item.displayName.toUpperCase() === 'SAVE & EXIT') {
                            item.disabled = true;
                        } else {
                            item.disabled = false;
                        }
                    });
                }
            });

    };

}) ();
