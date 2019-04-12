(function () {
    angular.module("admin.participants")
    .controller("adminParticipantTaxController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "participantGatewaySvc", "$scope", "validationService", "$location", "$uibModal", "uiAlertsService", "uiGridConstants", "$localStorage", "$confirm","$q"];
    function ctrlFn(participantSvc, participantGatewaySvc, $scope, validationService, $location, $uibModal, uiAlertsService, uiGridConstants, $localStorage, $confirm, $q) {
        var me = this;
        uiAlertsService.alerts = [];
        me.valSvc = validationService;
        me.participantGateway = participantGatewaySvc;
        me.participantService = participantSvc;
        me.participantService.validationContext.activeForm = 'Tax';
        me.taxWithholding = {};
        me.taxWithholding.taxYear = new Date().getFullYear();
        me.taxWithholding.taxItem = null;
        me.taxWithholding.ytdAmount = 0;
        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        me.spinnerStatus = { active: false };

        // validation
        $scope.$watch('taxForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                me.participantService.validationContext.taxForm = value;

                //Force the field validation
                if (me.participantService.validationContext.persistTabErrors) {
                    me.valSvc.setFormDirty($scope.taxForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            me.valSvc.setFormDirty($scope.taxForm);
        });

        me.clearFn = function () {
            me.taxWithholding = {};
            me.taxWithholding.taxYear = new Date().getFullYear();
            me.taxWithholding.taxItem = null;
            me.taxWithholding.ytdAmount = 0;
        }


        me.setTaxWithholding = function () {
            uiAlertsService.clearAlerts();
            if (me.taxWithholding.taxItem == null) {
                uiAlertsService.createErrorAlert('Tax item required');
            }
            if (me.taxWithholding.ytdAmount < 0 || angular.isUndefined(me.taxWithholding.ytdAmount)) {
                uiAlertsService.createErrorAlert('Withholding must be 0 or greater');
            }
            me.saveChangesFn(me.taxWithholding);
        }

        me.deleteTaxWithholding = function () {
            var promises = [];

            $confirm({
                    text:
                        'Deleting a Tax Withhholding is permanent and cannot be undone. The Tax Withholding will be permanently deleted. Do you want to proceed?'
                },
                { size: 'sm' }).then(
                function() {
                    uiAlertsService.clearAlerts();
                    me.spinnerStatus.active = true;

                    me.selectedTaxWithholding.forEach(function(taxWithholdings) {
                        promises.push(me.participantService.deleteTaxWithholding(taxWithholdings.taxItem.id));
                        me.gridOptions.data.splice(me.gridOptions.data.indexOf(taxWithholdings), 1);
                    });

                    $q.all(promises).then(function(results) {
                            var successfulCount = 0;

                            results.forEach(function(result) {
                                if (result.successful) successfulCount++;
                            });

                            if (successfulCount === me.selectedTaxWithholding.length) {
                                alert.type = 'success';
                                alert.message = 'Deleted ' + successfulCount + ' tax withholding(s).';
                            } else {
                                alert.type = 'warning';
                                alert.message = 'Unable to delete all tax withholding(s).';
                            }
                            uiAlertsService.clearAlerts();
                            uiAlertsService.addNewAlert(alert);

                            me.participantService.equityHolder.taxWithholdings = me.gridOptions.data;

                            me.selectedTaxWithholding = [];

                            me.spinnerStatus.active = false;

                        },
                        function(err) {
                            uiAlertsService.clearAlerts(alert);
                            uiAlertsService.createErrorAlert(err);
                            me.spinnerStatus.active = false;

                        });
                });

        }

        me.getTaxFilterOptions = function () {
            var opts = [];
            me.participantService.taxItemOptions.forEach(function (item) {
                var thing = { id: item, value: item.name };
                opts.push(thing);
            });
            return opts;
        }


        me.gridOptions = {
            columnDefs: [
                { field: 'taxYear', displayName: 'Tax Year', enableColumnMenu: false, enableCellEdit: me.safeForReadOnly, sort: { direction: uiGridConstants.DESC } },
                { field: 'taxItem', displayName: 'Tax Item', cellTemplate: '<div class="ui-grid-cell-contents">{{row.entity.taxItem.name}}</div>', enableColumnMenu: false, enableCellEdit: me.safeForReadOnly, editableCellTemplate: 'ui-grid/dropdownEditor', editDropdownOptionsFunction: me.getTaxFilterOptions },
                { field: 'ytdAmount', displayName: 'YTD Amount', enableColumnMenu: false, cellFilter: 'customCurrency : 2', type: 'number', cellClass: 'part-grid-align-number-right', headerCellClass: 'grid-align-left', enableCellEdit: me.safeForReadOnly }
            ]
        }

        me.formatDecimal = function() {
            if (angular.isNumber(me.taxWithholding.ytdAmount)) {
                me.taxWithholding.ytdAmount = me.taxWithholding.ytdAmount.toFixed(2);
            }
        }


        // Save changes to a withholding
        me.saveChangesFn = function (rowEntity, oldValue) {
            uiAlertsService.createSavingAlert();

            var savingItem = rowEntity;
            delete savingItem.$$hashKey;
            delete savingItem.taxItem.$$hashKey;
            var savePromise = me.participantService.saveTaxWithholding(savingItem);
            savePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();

                    // check for dupes, and if none add to the grid
                    var shouldAdd = true;

                    for (var i = 0; i < me.gridOptions.data.length; i++) {
                        if (me.gridOptions.data[i].taxYear === rowEntity.taxYear &&
                            me.gridOptions.data[i].taxItem.id === rowEntity.taxItem.id) {
                            if (angular.isDefined(oldValue)) {
                                if (oldValue.id !== rowEntity.taxItem.id) {
                                    shouldAdd = false;
                                    continue;
                                }
                            } else {
                                shouldAdd = false;
                                me.gridOptions.data[i].ytdAmount = rowEntity.ytdAmount;
                            }
                        }   
                    }
                    me.clearFn();

                    if (shouldAdd) {
                        me.gridOptions.data.push(rowEntity);
                    }
                }
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
        }

        // Get Data
        if (angular.isDefined(me.participantService.equityHolder.taxWithholdings) && me.participantService.equityHolder.taxWithholdings.length > 0) {
            me.gridOptions.data = me.participantService.equityHolder.taxWithholdings;
        } else {
            var dataPromise = me.participantService.getTaxWithholdingHistory(me.participantService.equityHolderId);
            dataPromise.then(function (data) {
                me.gridOptions.data = data.data;
            });
        }



    };
})();