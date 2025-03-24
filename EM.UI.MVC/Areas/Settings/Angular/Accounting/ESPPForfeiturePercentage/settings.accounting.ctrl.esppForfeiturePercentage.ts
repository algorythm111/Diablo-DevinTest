(function () {
    angular.module("settings.accounting").controller("settingsEsppForfeiturePercentageController", ctrlFn);
    ctrlFn.$inject = ["settingsEsppForfeiturePercentageService", "$confirm", "uiAlertsService", "$scope", "$q", "validationService", "$localStorage", "$state", "uiGridConstants", "$uibModal"];

    function ctrlFn(settingsEsppForfeiturePercentageService, $confirm, uiAlertsService, $scope, $q,  validationService,  $localStorage, $state, uiGridConstants, $uibModal) {
        var vm = this;
        vm.accessRestrictionConfigurations = $localStorage.userProfileLocal.accessRestrictionConfigurations;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2 && !vm.accessRestrictionConfigurations.readonlyGroups.includes(AccessRestrictionGroupComponents.AccountingESPPForfeiturePercent);

        vm.valSvc = validationService;
        uiAlertsService.alerts = [];
        vm.forfeiturepercentage = {};
        vm.forfeitureOptions = [];
        vm.isNewForfeiture = true;
        vm.selectedRates = [];
        vm.spinnerStatus = {
            active: true
        }
        
        // Data load

        vm.loadforfeitureoptions = function () {
            var promise = settingsEsppForfeiturePercentageService.getForfeitureOptions();
            promise.then(function (data) {
                vm.forfeitureOptions = settingsEsppForfeiturePercentageService.massageOptionsData(data);
                data.ppMonths.unshift({ id: "0", value: "ALL" });
                data.experienceGroups.unshift({ id: "0", value: "ALL" });
                console.log(data);
                vm.ppMonths = data.ppMonths;
                vm.experienceGroups = data.experienceGroups;
            });
            return promise;
        }

        var forfeiturePromise = vm.loadforfeitureoptions();
                     
        vm.changeDateFormat = function (date1) {
            var mm = date1.getMonth() + 1; // getMonth() is zero-based
            var dd = date1.getDate();
            return [(mm > 9 ? '' : '0') + mm, (dd > 9 ? '' : '0') + dd + date1.getFullYear()].join('');
        };

        vm.persistForfeiture = function () {
            uiAlertsService.clearAlerts();
            // check validation
            var activeForm = $scope.esppForfeiturePercentageForm;
            var isInValid = activeForm.$invalid;
            //settingsEsppForfeiturePercentageService.isInitialized.initialized = false;
            const alert = {} as IAlert;
            if (isInValid) {
                alert.type = "danger";
                alert.message = "There are missing fields required for save or erroneous entry. See fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                validationService.setFormDirty(activeForm);
                //settingsEsppForfeiturePercentageService.isInitialized.initialized = true;
            } else {                
                alert.type = "info";
                alert.message = "Saving...";
                uiAlertsService.addNewAlert(alert);
                vm.createForfeiturePercentage();

                //if (vm.isNewForfeiture) {
                //    vm.createForfeiturePercentage();
                //} else {
                //    vm.updateForfeiturePercentage();
                //}
            }
        }

        //create
        vm.createForfeiturePercentage = function () {
            var forfeiturepercent = {
                experienceGroupId: vm.forfeiturepercentage.experienceGroupId,
                asofdate: vm.forfeiturepercentage.asofdate,
                ppmonths: vm.forfeiturepercentage.ppmonths,
                forfeiturePct: vm.forfeiturepercentage.forfeiturePct,
                companyId: vm.forfeiturepercentage.companyId,
                strCombine: "0"
            }            
            var createPromise = settingsEsppForfeiturePercentageService.createEsppForfeiturePercentage(forfeiturepercent);
            createPromise.then(function (resp) {
                const alert = {} as IAlert;

                alert.message = "Forfeiture Percentage created successfully";
                alert.type = "success";
                uiAlertsService.addNewAlert(alert);
                console.log($state);
                vm.reloadData();               
            });
            createPromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);                
            });

            createPromise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };                
            });

        }

        vm.forfeiturePercentageGridOptions = {
            columnDefs: [

                { field: 'experienceGroup', displayName: 'Experience Group', enableColumnMenu: false, enableCellEdit: false, visible: true },
                { field: 'asofdate', displayName: 'Effective Date', enableColumnMenu: false, cellFilter: 'datetimeformat', filterCellFiltered: true, type: 'date', enableCellEdit: false, visible: true },
                { field: 'ppmonths', displayName: 'Purchase Period Months', enableColumnMenu: false, enableCellEdit: false, visible: true },
                { field: 'forfeiturePct', displayName: 'Forfeiture Experience Percentage', enableColumnMenu: false, enableCellEdit: false, visible: true, filter: { condition: uiGridConstants.filter.STARTS_WITH } },
                { field: 'statisticalForfeiturePct', displayName: 'Statistical Forfeiture Experience Percentage', enableColumnMenu: false, visible: true, filter: { condition: uiGridConstants.filter.STARTS_WITH } }
            ],
            allowCheckboxRemoval: true,
            allowRowClick: vm.safeForReadOnly
        };

        var dataPromise = settingsEsppForfeiturePercentageService.getEsppForfeiturePercentageList();
        dataPromise.then(function (data) {
            vm.forfeiturePercentageGridOptions.data = formatDataToShow(data);
        });

        vm.reloadData = function () {
            var dataPromise = settingsEsppForfeiturePercentageService.getEsppForfeiturePercentageList();
            dataPromise.then(function (data) {              
                vm.forfeiturePercentageGridOptions.data = formatDataToShow(data);
            });
        };
   
        function formatDataToShow(data) {
            data.forEach(function (item) {
                item.asOfDate = new Date(item.asOfDate);
                if (!item.experienceGroup || item.experienceGroup === null) {
                    item.experienceGroup = '--ALL--';
                }
                if (item.allPpMonths == 'Y') {
                    item.ppmonths = 'ALL';
                } else {
                    item.ppmonths = item.ppmonths;
                }
            });
            return data;
        };

        vm.onClickForfeiturePercentage = function (rowEntity) {
            uiAlertsService.clearAlerts();

            var forfPercentage = window.angular.copy(rowEntity);
            var modalPromise = $uibModal.open({
                templateUrl:
                    "/em/Areas/Settings/Angular/Accounting/ESPPForfeiturePercentage/settings.accounting.tmpl.modal.esppForfeiturePercentage.html",
                controller: "settingsAccountingEsppForfPercentDetailsController",
                controllerAs: 'ctrl',
                size: 'sm',
                resolve: {
                    forfPercentage: function () {
                        return forfPercentage;
                    }
                }
            });
            modalPromise.result.then(function (forfPercentage) {
                vm.isInitialized = false;
                vm.updateForfeiturePercentage(forfPercentage);
                 
            });
        };

        // update forfeiture percentage profile
        vm.updateForfeiturePercentage = function (rowEntity) {
            var forfeiturepercent = {
                id: rowEntity.id,
                forfeitureExpPctId: rowEntity.forfeitureExpPctId,
                experienceGroupId: rowEntity.experienceGroupId,
                asofdate: rowEntity.asofdate,
                ppmonths: rowEntity.ppmonths,
                forfeiturePct: rowEntity.forfeiturePct,
                companyId: rowEntity.companyId,
                strCombine: rowEntity.strCombine
            }
            var savePromise = settingsEsppForfeiturePercentageService.updateEsppForfeiturePercentage(forfeiturepercent);
            savePromise.then(function (resp) {
                //var alert = {};
                const alert = {} as IAlert;
                alert.type = "success";
                alert.message = "Update successful";
                vm.reloadData();                  
                uiAlertsService.addNewAlert(alert);                
            });
            savePromise.catch(function (err) {
                uiAlertsService.createErrorAlert(err);
                vm.settingsEsppForfeiturePercentageService.isInitialized.initialized = true;
            });
            savePromise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };
            });
        }


       // Delete
        vm.deleteSelected = function () {
            $confirm({ text: 'Deleting an Forfeiture Percentage value is permanent and cannot be undone. The Rate will no longer be available for expense calculations. Continue?' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                vm.spinnerStatus.active = true;
                var alert = {
                    type: 'info',
                    message: 'Deleting ' + vm.selectedRates.length + ' Forfeiture Percentage(s)...'
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                vm.selectedRates.forEach(function (forfeiture) {

                    promises.push(settingsEsppForfeiturePercentageService.deleteEsppForfeiturePercentage(forfeiture.forfeitureExpPctId));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;

                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === vm.selectedRates.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' Forfeiture Percentage(s).';
                    }
                    else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all Forfeiture Percentage(s).';
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);                    
                    vm.reloadData();

                    vm.spinnerStatus.active = false;

                }, function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                    vm.spinnerStatus.active = false;

                });
            });
        }
    }
})();